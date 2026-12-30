// Convert FDF Form Data to XML
//
// Shows how to read an FDF file and convert its form data into an XML file using Aspose.Pdf's
// FormDataConverter.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // FormDataConverter resides in this namespace

class Program
{
    static void Main()
    {
        const string fdfPath = "input.fdf";
        const string xmlPath = "output.xml";

        // Verify that the source FDF file exists
        if (!File.Exists(fdfPath))
        {
            Console.Error.WriteLine($"FDF file not found: {fdfPath}");
            return;
        }

        try
        {
            // FormDataConverter works with streams via its static ConvertFdfToXml method.
            // Open the FDF for reading and the target XML for writing.
            using (FileStream fdfStream = File.OpenRead(fdfPath))
            using (FileStream xmlStream = File.Create(xmlPath))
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
