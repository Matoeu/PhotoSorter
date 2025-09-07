using System;
using System.Linq;
using System.Text.RegularExpressions;
using IO = System.IO;
using MetadataExtractor;
using MetadataExtractor.Formats.Exif;

class Program
{
    static int Main(string[] args)
    {
        if (args.Length == 0 || !IO.Directory.Exists(args[0]))
        {
            Console.Error.WriteLine("Usage: dotnet run -- <path-to-photo-folder>");
            return 1;
        }

        string root = IO.Path.GetFullPath(args[0]);
        string[] exts = new[] { ".jpg", ".jpeg", ".jpe", ".png" };

        var files = IO.Directory.EnumerateFiles(root, "*.*", IO.SearchOption.TopDirectoryOnly)
                                .Where(p => exts.Contains(IO.Path.GetExtension(p).ToLowerInvariant()))
                                .ToList();

        int moved = 0, skipped = 0;

        foreach (var path in files)
        {
            try
            {
                DateTime date = GetBestDate(path);
                string dateFolder = date.ToString("yyyy-MM-dd");
                string targetDir = IO.Path.Combine(root, dateFolder);
                IO.Directory.CreateDirectory(targetDir);

                string fileName = IO.Path.GetFileName(path);
                string dest = IO.Path.Combine(targetDir, fileName);
                dest = EnsureUniquePath(dest);

                IO.File.Move(path, dest);
                Console.WriteLine($"Moved {fileName}  →  {dateFolder}");
                moved++;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Skipped: {IO.Path.GetFileName(path)} ({ex.Message})");
                skipped++;
            }
        }

        Console.WriteLine($"\nDone. Moved: {moved}, Skipped: {skipped}");
        return 0;
    }

    static DateTime GetBestDate(string path)
    {
        var exif = TryGetExifDate(path);
        if (exif.HasValue) return exif.Value;

        var fromName = TryParseDateFromFilename(IO.Path.GetFileName(path));
        if (fromName.HasValue) return fromName.Value;

        return IO.File.GetLastWriteTime(path);
    }

    static DateTime? TryGetExifDate(string path)
    {
        try
        {
            var dirs = ImageMetadataReader.ReadMetadata(path);
            var subIfd = dirs.OfType<ExifSubIfdDirectory>().FirstOrDefault();
            var ifd0 = dirs.OfType<ExifIfd0Directory>().FirstOrDefault();

            if (subIfd != null && subIfd.TryGetDateTime(ExifDirectoryBase.TagDateTimeOriginal, out var dt1))
                return dt1;
            if (subIfd != null && subIfd.TryGetDateTime(ExifDirectoryBase.TagDateTimeDigitized, out var dt2))
                return dt2;
            if (ifd0 != null && ifd0.TryGetDateTime(ExifDirectoryBase.TagDateTime, out var dt3))
                return dt3;

            return null;
        }
        catch
        {
            return null;
        }
    }

    static DateTime? TryParseDateFromFilename(string name)
    {
        var rx = new Regex(@"(?<!\d)(20\d{2})[-_]?([01]\d)[-_]?([0-3]\d)(?!\d)",
                           RegexOptions.Compiled);

        var m = rx.Match(name);
        if (!m.Success) return null;

        if (int.TryParse(m.Groups[1].Value, out int y) &&
            int.TryParse(m.Groups[2].Value, out int M) &&
            int.TryParse(m.Groups[3].Value, out int d))
        {
            try { return new DateTime(y, M, d); } catch { }
        }
        return null;
    }

    static string EnsureUniquePath(string destPath)
    {
        if (!IO.File.Exists(destPath)) return destPath;

        string dir = IO.Path.GetDirectoryName(destPath)!;
        string baseName = IO.Path.GetFileNameWithoutExtension(destPath);
        string ext = IO.Path.GetExtension(destPath);
        int i = 1;
        string candidate;
        do
        {
            candidate = IO.Path.Combine(dir, $"{baseName} ({i}){ext}");
            i++;
        } while (IO.File.Exists(candidate));
        return candidate;
    }
}
