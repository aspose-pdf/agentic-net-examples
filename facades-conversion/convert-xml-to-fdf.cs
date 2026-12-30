// Convert XML Form Data to FDF
//
// Shows how to read an XML file containing PDF form data and convert it to an FDF file using
// Aspose.Pdf's FormDataConverter, then save the result locally.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for input XML and output FDF files
        const string xmlPath = "input.xml";
        const string fdfPath = "output.fdf";

        // Verify that the XML file exists before attempting conversion
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"Error: XML file not found at '{xmlPath}'.");
            return;
        }

        try
        {
            // Open the XML file for reading and the FDF file for writing as streams
            using (FileStream xmlStream = File.OpenRead(xmlPath))
            using (FileStream fdfStream = File.Create(fdfPath))
            {
                // Convert the XML form data to FDF format using stream overloads
                FormDataConverter.ConvertXmlToFdf(xmlStream, fdfStream);
            }

            Console.WriteLine($"Conversion successful. FDF saved to '{fdfPath}'.");
        }
        catch (Exception ex)
        {
            // Handle any errors that may occur during conversion
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}
