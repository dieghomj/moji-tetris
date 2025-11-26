public static class Util
{
    public static string Truncate(this string value, int maxLength)
    {
        if (string.IsNullOrEmpty(value)) return value;
        return value.Length >= 0 ? value.Substring(0, value.Length - 1 - maxLength) : value;
    }
}