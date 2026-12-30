// Convert FDF to XML using FormDataConverter
//
// Shows how to convert an FDF file to XML with Aspose.Pdf.Facades.FormDataConverter, including path
// validation and stream handling.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

public class FdfXmlConverter
{
    // Converts an FDF file to XML using Aspose.Pdf.Facades.FormDataConverter.
    // sourcePath: path to the input .fdf file.
    // destinationPath: path where the resulting .xml will be saved.
    public static void ConvertFdfToXml(string sourcePath, string destinationPath)
    {
        // Validate source path.
        if (string.IsNullOrWhiteSpace(sourcePath))
            throw new ArgumentException("Source path must be provided.", nameof(sourcePath));

        if (!File.Exists(sourcePath))
            throw new FileNotFoundException("FDF source file not found.", sourcePath);

        // Ensure destination directory exists.
        string destDir = Path.GetDirectoryName(destinationPath);
        if (!string.IsNullOrEmpty(destDir) && !Directory.Exists(destDir))
            Directory.CreateDirectory(destDir);

        // ConvertFdfToXml is a static method – call it on the type directly.
        using (FileStream srcStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read))
        using (FileStream dstStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write))
        {
            FormDataConverter.ConvertFdfToXml(srcStream, dstStream);
        }
    }
}

// Simple entry point for a console application.
public class Program
{
    public static void Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.WriteLine("Usage: FdfXmlConverter <source.fdf> <destination.xml>");
            return;
        }

        try
        {
            FdfXmlConverter.ConvertFdfToXml(args[0], args[1]);
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
