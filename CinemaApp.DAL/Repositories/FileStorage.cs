using System.Globalization;

namespace CinemaApp.DAL.Repositories;

internal static class FileStorage
{
    private static readonly string DirectoryPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CinemaApp");

    public static string GetPath(string fileName)
    {
        Directory.CreateDirectory(DirectoryPath);
        var path = Path.Combine(DirectoryPath, fileName);
        if (!File.Exists(path)) File.WriteAllText(path, string.Empty);
        return path;
    }

    public static string[] Read(string fileName) => File.ReadAllLines(GetPath(fileName));

    public static void Write(string fileName, IEnumerable<string> lines) =>
        File.WriteAllLines(GetPath(fileName), lines);

    public static DateTime ParseDate(string value) =>
        DateTime.ParseExact(value, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    public static string FormatDate(DateTime value) =>
        value.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    public static decimal ParseDecimal(string value) =>
        decimal.Parse(value, NumberStyles.Number, CultureInfo.InvariantCulture);

    public static string FormatDecimal(decimal value) =>
        value.ToString("0.00", CultureInfo.InvariantCulture);
}
