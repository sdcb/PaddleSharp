using OpenCvSharp;
using Sdcb.PaddleInference;
using Sdcb.PaddleOCR.Models;
using System;

namespace Sdcb.PaddleOCR;

/// <summary>
/// Implements a PaddleOCR classifier using a PaddlePredictor.
/// </summary>
public class PaddleOcrClassifier : IDisposable
{
    private readonly PredictorPool _pool;

    /// <summary>
    /// Rotation threshold value used to determine if the image should be rotated.
    /// </summary>
    public double RotateThreshold { get; init; } = 0.75;

    /// <summary>
    /// The OcrShape used for the model.
    /// </summary>
    public OcrShape Shape { get; init; } = ClassificationModel.DefaultShape;

    /// <summary>
    /// The model generation, which picks the preprocessing:
    /// <see cref="ModelVersion.V2"/> to <see cref="ModelVersion.V4"/> for the PP-OCR v2.0 cls models (48×192 input),
    /// <see cref="ModelVersion.V5"/> for the PP-LCNet textline orientation models used by PP-OCRv5 (80×160 input).
    /// </summary>
    public ModelVersion Version { get; init; } = ModelVersion.V2;

    /// <summary>
    /// Initializes a new instance of the <see cref="PaddleOcrClassifier"/> class with a specified model and configuration.
    /// </summary>
    /// <param name="model">The <see cref="ClassificationModel"/> to use.</param>
    /// <param name="configure">The device and configure of the PaddleConfig, pass null to using model's DefaultDevice.</param>
    public PaddleOcrClassifier(ClassificationModel model, Action<PaddleConfig>? configure = null)
    {
        Shape = model.Shape;
        Version = model.Version;
        if (model.Version >= ModelVersion.V5) RotateThreshold = 0.5;
        PaddleConfig c = model.CreateConfig();
        model.ConfigureDevice(c, configure);

        _pool = new PredictorPool(c.CreatePredictor());
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaddleOcrClassifier"/> class with a specified configuration.
    /// </summary>
    /// <param name="config">A <see cref="PaddleConfig"/> object used to create the PaddlePredictor.</param>
    public PaddleOcrClassifier(PaddleConfig config) : this(config.CreatePredictor())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaddleOcrClassifier"/> class with a specified predictor.
    /// </summary>
    /// <param name="predictor">The <see cref="PaddlePredictor"/> to use.</param>
    public PaddleOcrClassifier(PaddlePredictor predictor)
    {
        _pool = new PredictorPool(predictor);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaddleOcrClassifier"/> class with a specified model directory.
    /// </summary>
    /// <param name="modelDir">The model directory.</param>
    public PaddleOcrClassifier(string modelDir) : this(PaddleConfig.FromModelDir(modelDir))
    {
    }

    /// <summary>
    /// Creates and returns a new instance of the <see cref="PaddleOcrClassifier"/> class.
    /// </summary>
    /// <returns>A new instance of the <see cref="PaddleOcrClassifier"/> class.</returns>
    public PaddleOcrClassifier Clone() => new(_pool.Root.Clone())
    {
        RotateThreshold = RotateThreshold,
        Shape = Shape,
        Version = Version,
    };

    /// <summary>
    /// Releases all resources used by the <see cref="PaddleOcrClassifier"/> object.
    /// </summary>
    public void Dispose() => _pool.Dispose();

    /// <summary>
    /// Determines whether the image should be rotated by 180 degrees based on the threshold value.
    /// </summary>
    /// <param name="src">The source image.</param>
    /// <returns>True if the image should be rotated, false otherwise.</returns>
    /// <exception cref="ArgumentException">Thrown if the source image size is 0.</exception>
    /// <exception cref="NotSupportedException">Thrown if the source image has a channel count other than 3 or 1.</exception>
    public bool ShouldRotate180(Mat src)
    {
        if (src.Empty())
        {
            throw new ArgumentException("src size should not be 0, wrong input picture provided?");
        }

        if (!(src.Channels() switch { 3 or 1 => true, _ => false }))
        {
            throw new NotSupportedException($"{nameof(src)} channel must be 3 or 1, provided {src.Channels()}.");
        }

        using Mat resized = Version >= ModelVersion.V5 ? ResizePaddingTextLine(src, Shape) : ResizePadding(src, Shape);
        using Mat normalized = Normalize(resized);

        using PredictorPool.Lease lease = _pool.Rent();
        PaddlePredictor predictor = lease.Predictor;
        using (PaddleTensor input = predictor.GetInputTensor(predictor.InputNames[0]))
        {
            input.Shape = new[] { 1, 3, normalized.Rows, normalized.Cols };
            float[] data = PaddleOcrDetector.ExtractMat(normalized);
            input.SetData(data);
        }
        if (!predictor.Run())
        {
            throw new Exception("PaddlePredictor(Classifier) run failed.");
        }

        using (PaddleTensor output = predictor.GetOutputTensor(predictor.OutputNames[0]))
        {
            float[] softmax = output.GetData<float>();
            float score = 0;
            int label = 0;
            for (int i = 0; i < softmax.Length; ++i)
            {
                if (softmax[i] > score)
                {
                    score = softmax[i];
                    label = i;
                }
            }

            return label % 2 == 1 && score > RotateThreshold;
        }
    }

    /// <summary>
    /// Processes the input image, and returns the resulting image.
    /// </summary>
    /// <param name="src">The source image.</param>
    /// <returns>The resulting image.</returns>
    /// <exception cref="ArgumentException">Thrown if the source image size is 0.</exception>
    /// <exception cref="NotSupportedException">Thrown if the source image has a channel count other than 3 or 1.</exception>
    public Mat Run(Mat src)
    {
        if (src.Empty())
        {
            throw new ArgumentException("src size should not be 0, wrong input picture provided?");
        }

        if (!(src.Channels() switch { 3 or 1 => true, _ => false }))
        {
            throw new NotSupportedException($"{nameof(src)} channel must be 3 or 1, provided {src.Channels()}.");
        }

        if (ShouldRotate180(src))
        {
            Cv2.Rotate(src, src, RotateFlags.Rotate180);
            return src;
        }
        else
        {
            return src;
        }
    }

    private static Mat ResizePadding(Mat src, OcrShape shape)
    {
        Size srcSize = src.Size();
        using Mat roi = srcSize.Width / srcSize.Height > shape.Width / shape.Height ?
            src[0, srcSize.Height, 0, (int)Math.Floor(1.0 * srcSize.Height * shape.Width / shape.Height)] :
            src.Clone();
        double scaleRate = 1.0 * shape.Height / srcSize.Height;
        Mat resized = roi.Resize(new Size(Math.Floor(roi.Width * scaleRate), shape.Height));
        if (resized.Width < shape.Width)
        {
            Cv2.CopyMakeBorder(resized, resized, 0, 0, 0, shape.Width - resized.Width, BorderTypes.Constant, Scalar.Black);
        }
        return resized;
    }

    /// <summary>
    /// Keeps the aspect ratio at the model height. A line wider than twice the model's aspect ratio (4:1 for 80×160)
    /// is classified from its left part only, squeezed into the model width; the rest of the width is padded black.
    /// Same recipe as SimdPaddleOCR: squeezing a whole long line flattens the glyphs until 0°/180° is noise, while a
    /// window of just the model's own 2:1 aspect is too short for upside-down Latin text.
    /// </summary>
    private static Mat ResizePaddingTextLine(Mat src, OcrShape shape)
    {
        Size srcSize = src.Size();
        int window = (long)shape.Height * srcSize.Width > 2L * shape.Width * srcSize.Height
            ? (int)(2L * shape.Width * srcSize.Height / shape.Height)
            : srcSize.Width;
        window = Math.Max(1, window);
        int width = (int)Math.Min(shape.Width, ((long)shape.Height * window + srcSize.Height - 1) / srcSize.Height);
        width = Math.Max(1, width);
        using Mat roi = src[0, srcSize.Height, 0, window];
        Mat resized = roi.Resize(new Size(width, shape.Height), 0, 0, InterpolationFlags.Linear);
        if (resized.Width < shape.Width)
        {
            Cv2.CopyMakeBorder(resized, resized, 0, 0, 0, shape.Width - resized.Width, BorderTypes.Constant, Scalar.Black);
        }
        return resized;
    }

    private static Mat Normalize(Mat src)
    {
        using Mat normalized = new();
        src.ConvertTo(normalized, MatType.CV_32FC3, 1.0 / 255);
        Mat[] bgr = normalized.Split();
        float[] scales = new[] { 2.0f, 2.0f, 2.0f };
        float[] means = new[] { 0.5f, 0.5f, 0.5f };
        for (int i = 0; i < bgr.Length; ++i)
        {
            bgr[i].ConvertTo(bgr[i], MatType.CV_32FC1, 1.0 * scales[i], (0.0 - means[i]) * scales[i]);
        }

        Mat dest = new();
        Cv2.Merge(bgr, dest);

        foreach (Mat channel in bgr)
        {
            channel.Dispose();
        }

        return dest;
    }
}
