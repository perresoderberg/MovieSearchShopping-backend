
namespace MB.Application.Utilities;
public static class ETagHelper
{    public static string ToETag(byte[] rowVersion)
    {
        return $"\"{Convert.ToBase64String(rowVersion)}\"";
    }

    public static byte[] FromETag(string etag)
    {
        return Convert.FromBase64String(etag.Trim('"'));
    }
}
