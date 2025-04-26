static class SubstringExtensions
{
    public static string EncloseWithQuoteMarks(this string value)
    {
        return '"' + value + '"';
    }

    public static string Between(this string value, string a, string b)
    {
        int posA = value.IndexOf(a);
        int posB = value.LastIndexOf(b);
        if (posA == -1)
        {
            return "";
        }
        if (posB == -1)
        {
            return "";
        }
        int adjustedPosA = posA + a.Length;
        if (adjustedPosA >= posB)
        {
            return "";
        }
        return value.Substring(adjustedPosA, posB - adjustedPosA);
    }

    /// <summary>
    /// Get string value after [first] a.
    /// </summary>
    public static string Before(this string value, string a)
    {
        int posA = value.IndexOf(a);
        if (posA == -1)
        {
            return "";
        }
        return value.Substring(0, posA);
    }

    /// <summary>
    /// Get string value after [last] a.
    /// </summary>
    public static string After(this string value, string a)
    {
        int posA = value.LastIndexOf(a);
        if (posA == -1)
        {
            return "";
        }
        int adjustedPosA = posA + a.Length;
        if (adjustedPosA >= value.Length)
        {
            return "";
        }
        return value.Substring(adjustedPosA);
	}

	public static string FirstPart(this string value, int length)
	{
		if (length <= 0)
			return "";
		else
			return value.Substring(0, System.Math.Min(value.Length, length)) + "...";
	}

	public static string LastPart(this string value, int length)
	{
		if (value.Length - length < 0)
			return "";
		else if (value.Length < length)
			return value;
		else
			return "..." + value.Substring(value.Length - length);
	}
}