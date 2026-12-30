// Convert FDF to XML Preserving Date Stamp
//
// Demonstrates how to use Aspose.Pdf's FormDataConverter to transform an FDF file into XML while
// keeping the original date stamp in the output filename.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input FDF file – assumed to contain a date stamp in its name, e.g., "form_20231130.fdf"
        const string inputFdfPath = "form_20231130.fdf";

        if (!File.Exists(inputFdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputFdfPath}");
            return;
        }

        // Preserve the original base name (including the date stamp) and change the extension to .xml
        string baseName = Path.GetFileNameWithoutExtension(inputFdfPath);
        string outputXmlPath = $"{baseName}.xml";

        try
        {
            // ConvertFdfToXml is a static method – call it on the type directly
            using (FileStream inputStream = new FileStream(inputFdfPath, FileMode.Open, FileAccess.Read))
            using (FileStream outputStream = new FileStream(outputXmlPath, FileMode.Create, FileAccess.Write))
            {
                FormDataConverter.ConvertFdfToXml(inputStream, outputStream);
            }

            Console.WriteLine($"Conversion successful. XML saved to '{outputXmlPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
