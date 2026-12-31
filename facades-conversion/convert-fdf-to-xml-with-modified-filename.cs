// Convert FDF to XML with Modified Filename using FormDataConverter
//
// Demonstrates how to convert an FDF file to XML using Aspose.Pdf's FormDataConverter and generate
// the output file name by appending "_converted" before the extension.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // FormDataConverter resides here

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string fdfPath = "input.fdf";

        if (!File.Exists(fdfPath))
        {
            Console.Error.WriteLine($"FDF file not found: {fdfPath}");
            return;
        }

        // Build the XML output filename by appending "_converted" before the extension
        string directory   = Path.GetDirectoryName(fdfPath) ?? string.Empty;
        string baseName    = Path.GetFileNameWithoutExtension(fdfPath);
        string xmlFileName = $"{baseName}_converted.xml";
        string xmlPath     = Path.Combine(directory, xmlFileName);

        // Convert FDF to XML – the API overload expects streams, not file paths
        using (FileStream fdfStream = File.OpenRead(fdfPath))
        using (FileStream xmlStream = File.Create(xmlPath))
        {
            // ConvertFdfToXml is a static method; call it via the type name
            FormDataConverter.ConvertFdfToXml(fdfStream, xmlStream);
        }

        Console.WriteLine($"FDF converted to XML: {xmlPath}");
    }
}