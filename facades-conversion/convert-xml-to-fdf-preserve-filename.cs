// Convert XML Form Data to FDF While Preserving Filename
//
// Demonstrates how to use Aspose.Pdf's FormDataConverter to transform an XML file containing form
// data into an FDF file, keeping the original file name and only changing the extension to .fdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Path to the source XML file containing form data
        const string inputXmlPath = "input.xml";

        // Verify the XML file exists
        if (!File.Exists(inputXmlPath))
        {
            Console.Error.WriteLine($"Error: XML file not found at '{inputXmlPath}'.");
            return;
        }

        // Preserve the original filename and change the extension to .fdf
        string outputFdfPath = Path.ChangeExtension(inputXmlPath, ".fdf");

        try
        {
            // FormDataConverter works with streams, not file paths.
            // ConvertXmlToFdf is a static method, so call it on the type directly.
            using (FileStream xmlStream = File.OpenRead(inputXmlPath))
            using (FileStream fdfStream = File.Create(outputFdfPath))
            {
                FormDataConverter.ConvertXmlToFdf(xmlStream, fdfStream);
            }

            Console.WriteLine($"Successfully converted '{inputXmlPath}' to '{outputFdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}
