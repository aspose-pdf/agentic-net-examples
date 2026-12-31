// Convert FDF File to XML
//
// Demonstrates how to convert a single FDF file to XML using Aspose.Pdf's FormDataConverter and
// save the resulting XML locally.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for input FDF and output XML
        const string fdfPath = "input.fdf";
        const string xmlPath = "output.xml";

        // Verify the FDF file exists
        if (!File.Exists(fdfPath))
        {
            Console.Error.WriteLine($"FDF file not found: {fdfPath}");
            return;
        }

        try
        {
            // ConvertFdfToXml is a static method; call it via the class name.
            using (FileStream fdfStream = new FileStream(fdfPath, FileMode.Open, FileAccess.Read))
            using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
            {
                FormDataConverter.ConvertFdfToXml(fdfStream, xmlStream);
            }

            Console.WriteLine($"FDF successfully converted to XML: {xmlPath}");
        }
        catch (Exception ex)
        {
            // Handle any errors that may occur during conversion
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}