using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using PrinterConerver.Util;

namespace PdfConverter.Controllers;

[ApiController]
[Route("api/pdf")]
public class PdfConvertController : Controller
{
    /// <summary>
    ///     pdf转图片后转pdf
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [HttpPost("reset")]
    public async Task<IActionResult> Reset(IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest("Please select a file to upload.");
        if (!IsPdf(file)) return BadRequest("请上传正确的pdf文件");

        using var stream = file.OpenReadStream();
        var resetPdfStream = new MemoryStream();

        // Assume PdfUtil.Reset returns a Stream object containing the reset PDF content.
        var pdf = PdfUtil.Reset(stream);
        pdf.CopyTo(resetPdfStream);
        resetPdfStream.Seek(0, SeekOrigin.Begin); // Reset the position of the stream to the beginning.

        var fileName = file.FileName;
        var fileExt = Path.GetExtension(fileName);
        var provider = new FileExtensionContentTypeProvider();
        var contentType = provider.TryGetContentType(fileExt, out var contentTypeResult)
            ? contentTypeResult
            : "application/octet-stream";

        return File(resetPdfStream, contentType, fileName);
    }


    private bool IsPdf(IFormFile file)
    {
        // 检查 MIME 类型
        if (file.ContentType != "application/pdf") return false;

        // 检查文件签名
        using var stream = file.OpenReadStream();
        // 读取文件头部
        var header = new byte[4];
        stream.Read(header, 0, 4);

        // PDF 文件的签名通常是 "%PDF-"
        var signature = Encoding.ASCII.GetString(header);
        return signature.StartsWith("%PDF");
    }
}