using OpenCvSharp;
using Sdcb.PaddleOCR.Models;
using Sdcb.PaddleOCR.Models.Local;
using Sdcb.PaddleOCR.Models.Online;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Xunit;
using Xunit.Abstractions;

namespace Sdcb.PaddleOCR.Tests;

public class ModelsTest(ITestOutputHelper console)
{
    [Fact]
    public void FastCheckOCRChineseV5()
    {
        Console.WriteLine($"Running ChineseV5 test on {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})");
        FullOcrModel model = LocalFullModels.ChineseV5;
        FastCheck(model);
    }

    [Fact]
    public void FastCheckOCREnglishV5()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX) && RuntimeInformation.OSArchitecture == Architecture.Arm64)
        {
            Console.WriteLine("Skipping EnglishV5 test on macOS arm64 due to known issues: https://github.com/PaddlePaddle/Paddle/issues/72413");
            return;
        }

        Console.WriteLine($"Running EnglishV5 test on {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})");
        FullOcrModel model = LocalFullModels.EnglishV5;
        FastCheck(model);
    }

    [Fact]
    public async Task FastCheckOCREnglishV5Online()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX) && RuntimeInformation.OSArchitecture == Architecture.Arm64)
        {
            Console.WriteLine("Skipping EnglishV5 online test on macOS arm64 due to known issues: https://github.com/PaddlePaddle/Paddle/issues/72413");
            return;
        }

        Console.WriteLine($"Running EnglishV5 online test on {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})");
        FullOcrModel model = await (OnlineFullModels.EnglishV5 with { ClsModel = null }).DownloadAsync();
        FastCheck(model);
    }

    [Fact]
    public async Task RotatedAndVerticalLinesOnline()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX) && RuntimeInformation.OSArchitecture == Architecture.Arm64)
        {
            Console.WriteLine("Skipping: PaddleOcrAll leaves out the classifier on macOS arm64: https://github.com/PaddlePaddle/Paddle/issues/72413");
            return;
        }

        // one line drawn four ways: horizontal, upside down, top-to-bottom and bottom-to-top. Vertical crops are turned
        // 90° clockwise, the textline orientation classifier fixes the ones that end up upside down.
        FullOcrModel model = await OnlineFullModels.ChineseV5.DownloadAsync();
        using Mat line = new(new Size(560, 70), MatType.CV_8UC3, Scalar.White);
        Cv2.PutText(line, "PaddleSharp 2026", new Point(10, 52), HersheyFonts.HersheySimplex, 1.6, Scalar.Black, 3);

        using Mat canvas = new(new Size(1000, 1000), MatType.CV_8UC3, Scalar.White);
        using Mat upsideDown = line.Flip(FlipMode.XY);
        using Mat topToBottom = new();
        using Mat bottomToTop = new();
        Cv2.Rotate(line, topToBottom, RotateFlags.Rotate90Clockwise);
        Cv2.Rotate(line, bottomToTop, RotateFlags.Rotate90Counterclockwise);
        line.CopyTo(canvas[new Rect(40, 40, line.Width, line.Height)]);
        upsideDown.CopyTo(canvas[new Rect(40, 200, line.Width, line.Height)]);
        topToBottom.CopyTo(canvas[new Rect(700, 40, topToBottom.Width, topToBottom.Height)]);
        bottomToTop.CopyTo(canvas[new Rect(850, 40, bottomToTop.Width, bottomToTop.Height)]);

        using PaddleOcrAll all = new(model)
        {
            AllowRotateDetection = true,
            Enable180Classification = true,
        };
        PaddleOcrResult result = all.Run(canvas);
        foreach (PaddleOcrResultRegion region in result.Regions)
        {
            console.WriteLine($"Text: {region.Text}, Score: {region.Score}, RectCenter: {region.Rect.Center}, RectSize: {region.Rect.Size}, Angle: {region.Rect.Angle}");
        }
        // the detector may split a line at the space, so count the words instead of the regions
        string[] words = result.Regions.SelectMany(r => r.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToArray();
        Assert.Equal(4, words.Count(w => w == "PaddleSharp"));
        Assert.Equal(4, words.Count(w => w == "2026"));
        Assert.Equal(8, words.Length);
    }

    [Fact]
    public async Task ReusesPredictorsAcrossCallsAndThreads()
    {
        FullOcrModel model = await (OnlineFullModels.ChineseV5 with { ClsModel = null }).DownloadAsync();
        byte[] sampleImageData = File.ReadAllBytes(@"./samples/vsext.png");
        using PaddleOcrAll all = new(model) { AllowRotateDetection = true };
        using Mat src = Cv2.ImDecode(sampleImageData, ImreadModes.Color);
        string expected = all.Run(src).Text;
        Assert.NotEmpty(expected);
        string[] parallel = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(() =>
        {
            using Mat copy = src.Clone();
            return all.Run(copy).Text;
        })));
        Assert.All(parallel, t => Assert.Equal(expected, t));
        Assert.Equal(expected, all.Run(src).Text);
    }

    private void FastCheck(FullOcrModel model)
    {
        // from: https://visualstudio.microsoft.com/wp-content/uploads/2021/11/Home-page-extension-visual-updated.png
        byte[] sampleImageData = File.ReadAllBytes(@"./samples/vsext.png");

        using (PaddleOcrAll all = new(model)
        {
            AllowRotateDetection = true,
            Enable180Classification = false,
        })
        {
            // Load local file by following code:
            // using (Mat src2 = Cv2.ImRead(@"C:\test.jpg"))
            using (Mat src = Cv2.ImDecode(sampleImageData, ImreadModes.Color))
            {
                PaddleOcrResult result = all.Run(src);
                console.WriteLine("Detected all texts: \n" + result.Text);
                Console.WriteLine("Detected all texts: \n" + result.Text);
                foreach (PaddleOcrResultRegion region in result.Regions)
                {
                    console.WriteLine($"Text: {region.Text}, Score: {region.Score}, RectCenter: {region.Rect.Center}, RectSize:    {region.Rect.Size}, Angle: {region.Rect.Angle}");
                }
            }
        }
    }

    [Fact]
    public async Task QueuedOCR()
    {
        Console.WriteLine($"Running QueuedOCR test on {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})");
        FullOcrModel model = LocalFullModels.ChineseV5;

        // from: https://visualstudio.microsoft.com/wp-content/uploads/2021/11/Home-page-extension-visual-updated.png
        byte[] sampleImageData = File.ReadAllBytes(@"./samples/vsext.png");

        using QueuedPaddleOcrAll all = new(() => new PaddleOcrAll(model)
        {
            AllowRotateDetection = true,
            Enable180Classification = false,
        }, consumerCount: 1, boundedCapacity: 64);

        {
            // Load local file by following code:
            // using (Mat src2 = Cv2.ImRead(@"C:\test.jpg"))
            using (Mat src = Cv2.ImDecode(sampleImageData, ImreadModes.Color))
            {
                PaddleOcrResult result = await all.Run(src);
                console.WriteLine("Detected all texts: \n" + result.Text);
                Console.WriteLine("Detected all texts: \n" + result.Text);
                foreach (PaddleOcrResultRegion region in result.Regions)
                {
                    console.WriteLine($"Text: {region.Text}, Score: {region.Score}, RectCenter: {region.Rect.Center}, RectSize:    {region.Rect.Size}, Angle: {region.Rect.Angle}");
                }
            }
        }
    }

    [Fact]
    public async Task FastCheckOCR()
    {
        // EnglishV3 is not working in macos-arm64, so we use ChineseV5 instead: https://github.com/PaddlePaddle/Paddle/issues/72413
        // ----------------------
        // Error Message Summary:
        // ----------------------
        // NotFoundError: No allocator found for the place, Place(undefined:0)
        //   [Hint: Expected iter != allocators.end(), but received iter == allocators.end().] (at /Users/runner/work/PaddleSharp/PaddleSharp/paddle-src/paddle/phi/core/memory/allocation/allocator_facade.cc:381)
        //   [operator < matmul > error]
        // The active test run was aborted. Reason: Test host process crashed
        FullOcrModel model = await (OnlineFullModels.ChineseV5 with { ClsModel = null }).DownloadAsync();

        // from: https://visualstudio.microsoft.com/wp-content/uploads/2021/11/Home-page-extension-visual-updated.png
        byte[] sampleImageData = File.ReadAllBytes(@"./samples/vsext.png");

        using (PaddleOcrAll all = new(model)
        {
            AllowRotateDetection = true,
            Enable180Classification = false,
        })
        {
            // Load local file by following code:
            // using (Mat src2 = Cv2.ImRead(@"C:\test.jpg"))
            using (Mat src = Cv2.ImDecode(sampleImageData, ImreadModes.Color))
            {
                Stopwatch sw = Stopwatch.StartNew();
                PaddleOcrResult result = all.Run(src);
                console.WriteLine($"lapsed={sw.ElapsedMilliseconds} ms");
                console.WriteLine("Detected all texts: \n" + result.Text);
                foreach (PaddleOcrResultRegion region in result.Regions)
                {
                    console.WriteLine($"Text: {region.Text}, Score: {region.Score}, RectCenter: {region.Rect.Center}, RectSize:    {region.Rect.Size}, Angle: {region.Rect.Angle}");
                }
            }
        }
    }

    [Fact]
    public async Task V4DetOnly()
    {
        DetectionModel detModel = await OnlineDetectionModel.ChineseV4.DownloadAsync();

        using (Mat src = Cv2.ImRead(@"./samples/5ghz.jpg"))
        using (PaddleOcrDetector r = new(detModel))
        {
            Stopwatch sw = Stopwatch.StartNew();
            RotatedRect[] rects = r.Run(src);
            console.WriteLine($"elapsed={sw.ElapsedMilliseconds}ms");
            console.WriteLine($"Detected {rects.Length} rects.");
        }
    }

    [Fact]
    public async Task V4RecOnly()
    {
        RecognizationModel recModel = await LocalDictOnlineRecognizationModel.ChineseV4.DownloadAsync();

        using (Mat src = Cv2.ImRead(@"./samples/5ghz.jpg"))
        using (PaddleOcrRecognizer r = new(recModel))
        {
            Stopwatch sw = Stopwatch.StartNew();
            PaddleOcrRecognizerResult result = r.Run(src);
            console.WriteLine($"elapsed={sw.ElapsedMilliseconds}ms");
            console.WriteLine(result.ToString());
            Assert.True(result.Score > 0.9);
        }
    }

    [Fact]
    public void SingleCharRecognitionTest()
    {
        console.WriteLine(
            $"Running SingleChar test on {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})");

        FullOcrModel model = LocalFullModels.ChineseV5;
        byte[] sampleImageData = File.ReadAllBytes(@"./samples/vsext.png");

        using PaddleOcrAll all = new(model)
        {
            AllowRotateDetection = true,
            Enable180Classification = false,
        };

        using Mat src = Cv2.ImDecode(sampleImageData, ImreadModes.Color);
        PaddleOcrResult result = all.Run(src);
        console.WriteLine("Detected all texts: \n" + result.Text);

        Assert.NotEmpty(result.Regions);

        foreach (PaddleOcrResultRegion region in result.Regions)
        {
            console.WriteLine($"Text: {region.Text}, Score: {region.Score}");
            console.WriteLine($"Chars count: {region.Chars.Count}");

            // Verify indices are properly set and sequential
            for (int i = 0; i < region.Chars.Count; i++)
            {
                RecognizedChar singleChar = region.Chars[i];
                Assert.Equal(i, singleChar.Index);
                Assert.NotNull(singleChar.Character);
                Assert.True(singleChar.Score > 0, $"Character '{singleChar.Character}' should have a positive score");

                console.WriteLine(
                    $"  Char[{singleChar.Index}]: '{singleChar.Character}', Score: {singleChar.Score:F3}");
            }

            // Verify the concatenated single characters match the full text
            string reconstructedText = string.Join("", region.Chars.Select(c => c.Character));
            Assert.Equal(region.Text, reconstructedText);
        }
    }
}