using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace PrinterUtility.Http;

public class StreamContentWithProgress : HttpContent
{
    private readonly Stream _stream;
    private readonly long _size;
    private readonly IProgress<double> _progress;

    public StreamContentWithProgress(Stream stream, long size, IProgress<double> progress)
    {
        _stream = stream ?? throw new ArgumentNullException(nameof(stream));
        _size = size;
        _progress = progress;
    }

    protected override async Task SerializeToStreamAsync(Stream stream, TransportContext context)
    {
        var buffer = new byte[81920];
        long totalUploaded = 0;
        int read;

        while ((read = await _stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
        {
            await stream.WriteAsync(buffer, 0, read);
            totalUploaded += read;
            _progress?.Report((totalUploaded * 100.0) / _size); // 百分比进度
        }
    }

    protected override bool TryComputeLength(out long length)
    {
        length = _size;
        return true;
    }
}
