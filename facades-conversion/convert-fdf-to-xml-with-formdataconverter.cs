// Convert FDF to XML with FormDataConverter
//
// Demonstrates how to use Aspose.Pdf's FormDataConverter to convert an FDF file to XML using
// FileStream paths that contain underscores and hyphens.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths may contain underscores and hyphens – they are valid file name characters.
        const string inputFdfPath  = @"C:\Data\form_data_2023-08_fdf.fdf";
        const string outputXmlPath = @"C:\Data\converted_form-data.xml";

        // Verify that the input FDF file exists.
        if (!File.Exists(inputFdfPath))
        {
            Console.Error.WriteLine($"Input FDF file not found: {inputFdfPath}");
            return;
        }

        try
        {
            // Open the FDF file for reading and the XML file for writing using FileStream.
            // Only the streams need deterministic disposal; FormDataConverter is not disposable.
            using (FileStream fdfStream = new FileStream(inputFdfPath, FileMode.Open, FileAccess.Read))
            using (FileStream xmlStream = new FileStream(outputXmlPath, FileMode.Create, FileAccess.Write))
            {
                // Convert the FDF content to XML. The method is static, so call it via the type name.
                FormDataConverter.ConvertFdfToXml(fdfStream, xmlStream);
            }

            Console.WriteLine($"FDF successfully converted to XML: {outputXmlPath}");
        }
        catch (Exception ex)
        {
            // Handle any errors that may occur during conversion.
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}