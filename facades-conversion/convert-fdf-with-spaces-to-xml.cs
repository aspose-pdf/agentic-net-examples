// Convert FDF to XML with FormDataConverter and Stream Handling
//
// Demonstrates converting an FDF file whose name contains spaces to XML using Aspose.Pdf's
// FormDataConverter while correctly managing file streams.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths – the FDF file name contains spaces, so use a verbatim string.
        string inputFdfPath = @"C:\Temp\My Form Data.fdf";
        string outputXmlPath = @"C:\Temp\My Form Data.xml";

        if (!File.Exists(inputFdfPath))
        {
            Console.Error.WriteLine($"Input FDF not found: {inputFdfPath}");
            return;
        }

        try
        {
            // Open streams for the source FDF and the destination XML.
            // Only the streams need deterministic disposal; FormDataConverter does not implement IDisposable.
            using (FileStream fdfStream = File.OpenRead(inputFdfPath))
            using (FileStream xmlStream = File.Create(outputXmlPath))
            {
                // Convert using the static method overload that works with streams.
                FormDataConverter.ConvertFdfToXml(fdfStream, xmlStream);
            }

            Console.WriteLine($"Conversion successful: {outputXmlPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
