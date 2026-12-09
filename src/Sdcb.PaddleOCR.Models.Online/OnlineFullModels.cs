using Sdcb.PaddleOCR.Models.Details;
using System.Threading;
using System.Threading.Tasks;

namespace Sdcb.PaddleOCR.Models.Online;

/// <summary>
/// Class for online full ocr models.
/// </summary>
/// <remarks>
/// Contains static instances for commonly used models and a method for downloading a full OCR model.
/// </remarks>
public record class OnlineFullModels(OnlineDetectionModel DetModel, OnlineClassificationModel? ClsModel, LocalDictOnlineRecognizationModel RecModel)
{
    /// <summary>
    /// Downloads a full OCR model asynchronously.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns><see cref="FullOcrModel"/> instance.</returns>
    public async Task<FullOcrModel> DownloadAsync(CancellationToken cancellationToken = default)
    {
        FileDetectionModel localDetModel = await DetModel.DownloadAsync(cancellationToken);
        FileClassificationModel? localClsModel = ClsModel != null ? await ClsModel.DownloadAsync(cancellationToken) : null;
        RecognizationModel localRecModel = await RecModel.DownloadAsync(cancellationToken);
        return new FullOcrModel(localDetModel, localClsModel, localRecModel);
    }

    /// <summary>
    /// The Chinese mobile V5 version.
    /// </summary>
    public readonly static OnlineFullModels ChineseV5 = new(OnlineDetectionModel.ChineseV5, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.ChineseV5);

    /// <summary>
    /// The Chinese Server V5 version.
    /// </summary>
    public readonly static OnlineFullModels ChineseServerV5 = new(OnlineDetectionModel.ChineseServerV5, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.ChineseServerV5);

    /// <summary>
    /// The English V5 version.
    /// </summary>
    public readonly static OnlineFullModels EnglishV5 = new(OnlineDetectionModel.ChineseV5, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.EnglishV5);

    /// <summary>
    /// The Korean V5 version.
    /// </summary>
    public readonly static OnlineFullModels KoreanV5 = new(OnlineDetectionModel.ChineseV5, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.KoreanV5);

    /// <summary>
    /// The Latin V5 version.
    /// </summary>
    public readonly static OnlineFullModels LatinV5 = new(OnlineDetectionModel.ChineseV5, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.LatinV5);

    /// <summary>
    /// The East Slavic V5 version.
    /// </summary>
    public readonly static OnlineFullModels EastSlavicV5 = new(OnlineDetectionModel.ChineseV5, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.EastSlavicV5);

    /// <summary>
    /// The Thai V5 version.
    /// </summary>
    public readonly static OnlineFullModels ThaiV5 = new(OnlineDetectionModel.ChineseV5, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.ThaiV5);

    /// <summary>
    /// The Greek V5 version.
    /// </summary>
    public readonly static OnlineFullModels GreekV5 = new(OnlineDetectionModel.ChineseV5, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.GreekV5);

    /// <summary>
    /// The Cyrillic V5 version.
    /// </summary>
    public readonly static OnlineFullModels CyrillicV5 = new(OnlineDetectionModel.ChineseV5, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.CyrillicV5);

    /// <summary>
    /// The Arabic V5 version.
    /// </summary>
    public readonly static OnlineFullModels ArabicV5 = new(OnlineDetectionModel.ChineseV5, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.ArabicV5);

    /// <summary>
    /// The Devanagari V5 version.
    /// </summary>
    public readonly static OnlineFullModels DevanagariV5 = new(OnlineDetectionModel.ChineseV5, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.DevanagariV5);

    /// <summary>
    /// The Telugu V5 version.
    /// </summary>
    public readonly static OnlineFullModels TeluguV5 = new(OnlineDetectionModel.ChineseV5, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.TeluguV5);

    /// <summary>
    /// The Tamil V5 version.
    /// </summary>
    public readonly static OnlineFullModels TamilV5 = new(OnlineDetectionModel.ChineseV5, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.TamilV5);

    /// <summary>
    /// The Chinese V4 version.
    /// </summary>
    public readonly static OnlineFullModels ChineseV4 = new(OnlineDetectionModel.ChineseV4, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.ChineseV4);

    /// <summary>
    /// The Chinese Server V4 version.
    /// </summary>
    public readonly static OnlineFullModels ChineseServerV4 = new(OnlineDetectionModel.ChineseServerV4, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.ChineseV4);

    /// <summary>
    /// The English V4 version.
    /// </summary>
    public readonly static OnlineFullModels EnglishV4 = new(OnlineDetectionModel.ChineseV4, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.EnglishV4);

    /// <summary>
    /// The Korean V4 version.
    /// </summary>
    public readonly static OnlineFullModels KoreanV4 = new(OnlineDetectionModel.ChineseV4, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.KoreanV4);

    /// <summary>
    /// The Japan V4 version.
    /// </summary>
    public readonly static OnlineFullModels JapanV4 = new(OnlineDetectionModel.ChineseV4, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.JapanV4);

    /// <summary>
    /// The Telugu V4 version.
    /// </summary>
    public readonly static OnlineFullModels TeluguV4 = new(OnlineDetectionModel.ChineseV4, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.TeluguV4);

    /// <summary>
    /// The Kannada V4 version.
    /// </summary>
    public readonly static OnlineFullModels KannadaV4 = new(OnlineDetectionModel.ChineseV4, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.KannadaV4);

    /// <summary>
    /// The Tamil V4 version.
    /// </summary>
    public readonly static OnlineFullModels TamilV4 = new(OnlineDetectionModel.ChineseV4, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.TamilV4);

    /// <summary>
    /// The Arabic V4 version.
    /// </summary>
    public readonly static OnlineFullModels ArabicV4 = new(OnlineDetectionModel.ChineseV4, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.ArabicV4);

    /// <summary>
    /// The Devanagari V4 version.
    /// </summary>
    public readonly static OnlineFullModels DevanagariV4 = new(OnlineDetectionModel.ChineseV4, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.DevanagariV4);



    /// <summary>
    /// The Chinese Server version 2.
    /// </summary>
    public readonly static OnlineFullModels ChineseServerV2 = new(OnlineDetectionModel.ChineseServerV2, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.ChineseServerV2);

    /// <summary>
    /// The Chinese V2 version.
    /// </summary>
    public readonly static OnlineFullModels ChineseV2 = new(OnlineDetectionModel.ChineseV2, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.ChineseV3);

    /// <summary>
    /// The Chinese V3 version.
    /// </summary>
    public readonly static OnlineFullModels ChineseV3 = new(OnlineDetectionModel.ChineseV3, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.ChineseV3);

    /// <summary>
    /// The slim version of Chinese V3.
    /// </summary>
    public readonly static OnlineFullModels ChineseV3Slim = new(OnlineDetectionModel.ChineseV3Slim, OnlineClassificationModel.ChineseMobileSlimV2, LocalDictOnlineRecognizationModel.ChineseV3Slim);

    /// <summary>
    /// The English V3 version.
    /// </summary>
    public readonly static OnlineFullModels EnglishV3 = new(OnlineDetectionModel.EnglishV3, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.EnglishV3);

    /// <summary>
    /// The slim version of English V3.
    /// </summary>
    public readonly static OnlineFullModels EnglishV3Slim = new(OnlineDetectionModel.EnglishV3Slim, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.EnglishV3Slim);

    /// <summary>
    /// The Korean V3 version.
    /// </summary>
    public readonly static OnlineFullModels KoreanV3 = new(OnlineDetectionModel.MultiLanguageV3, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.KoreanV3);

    /// <summary>
    /// The Japan V3 version.
    /// </summary>
    public readonly static OnlineFullModels JapanV3 = new(OnlineDetectionModel.MultiLanguageV3, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.JapanV3);

    /// <summary>
    /// The Traditional Chinese V3 version.
    /// </summary>
    public readonly static OnlineFullModels TraditionalChineseV3 = new(OnlineDetectionModel.ChineseV3, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.TraditionalChineseV3);

    /// <summary>
    /// The Telugu V3 version.
    /// </summary>
    public readonly static OnlineFullModels TeluguV3 = new(OnlineDetectionModel.MultiLanguageV3, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.TeluguV3);

    /// <summary>
    /// The Kannada V3 version.
    /// </summary>
    public readonly static OnlineFullModels KannadaV3 = new(OnlineDetectionModel.MultiLanguageV3, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.KannadaV3);

    /// <summary>
    /// The Tamil V3 version.
    /// </summary>
    public readonly static OnlineFullModels TamilV3 = new(OnlineDetectionModel.MultiLanguageV3, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.TamilV3);

    /// <summary>
    /// The Latin V3 version.
    /// </summary>
    public readonly static OnlineFullModels LatinV3 = new(OnlineDetectionModel.MultiLanguageV3, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.LatinV3);

    /// <summary>
    /// The Arabic V3 version.
    /// </summary>
    public readonly static OnlineFullModels ArabicV3 = new(OnlineDetectionModel.MultiLanguageV3, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.ArabicV3);

    /// <summary>
    /// The Cyrillic V3 version.
    /// </summary>
    public readonly static OnlineFullModels CyrillicV3 = new(OnlineDetectionModel.MultiLanguageV3, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.CyrillicV3);

    /// <summary>
    /// The Devanagari V3 version.
    /// </summary>
    public readonly static OnlineFullModels DevanagariV3 = new(OnlineDetectionModel.MultiLanguageV3, OnlineClassificationModel.TextLineOrientation, LocalDictOnlineRecognizationModel.DevanagariV3);
}
