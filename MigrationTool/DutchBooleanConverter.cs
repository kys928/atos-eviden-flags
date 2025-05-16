using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

public class DutchBooleanConverter : BooleanConverter
{
    public override object? ConvertFromString(
        string? text,
        IReaderRow row,
        MemberMapData memberMapData
    )
    {
        if (string.IsNullOrWhiteSpace(text))
            return base.ConvertFromString(text, row, memberMapData);

        var normalized = text.Trim().ToLowerInvariant();

        if (normalized == "ja")
            return true;
        if (normalized == "nee")
            return false;

        return base.ConvertFromString(text, row, memberMapData);
    }
}
