using Microsoft.AspNetCore.Http;

namespace BlogCoreBack.Application.Common.Helpers;

public static class FileConversionHelper
{
    public static async Task<byte[]?> ToByteArrayAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return null;

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        return ms.ToArray();
    }
}
