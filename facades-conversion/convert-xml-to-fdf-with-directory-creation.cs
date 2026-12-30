// Convert XML to FDF with Directory Creation
//
// Demonstrates how to use Aspose.Pdf's FormDataConverter to convert an XML file to an FDF file,
// creating the output directory if it does not already exist.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string xmlPath = "input.xml";
        // Output directory can be built at runtime.
        string outputDir = "output";
        // Ensure the directory exists before creating the FDF file.
        Directory.CreateDirectory(outputDir);
        string fdfPath = Path.Combine(outputDir, "output.fdf");

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        try
        {
            // ConvertXmlToFdf is a static method; call it via the class name.
            using (FileStream xmlStream = File.OpenRead(xmlPath))
            using (FileStream fdfStream = File.Create(fdfPath))
            {
                FormDataConverter.ConvertXmlToFdf(xmlStream, fdfStream);
            }

            Console.WriteLine($"FDF file successfully created at: {fdfPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}