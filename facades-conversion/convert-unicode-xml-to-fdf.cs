// Convert XML with Unicode to FDF using FormDataConverter
//
// Demonstrates how to read an XML file containing Unicode characters as a binary stream and convert
// it to an FDF file while preserving the original encoding using Aspose.Pdf's FormDataConverter.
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
        const string fdfPath = "output.fdf";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Open the XML file as a binary stream to preserve Unicode encoding.
        using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read))
        // Create the output FDF file stream.
        using (FileStream fdfStream = new FileStream(fdfPath, FileMode.Create, FileAccess.Write))
        {
            // FormDataConverter does not implement IDisposable and its conversion method is static.
            FormDataConverter.ConvertXmlToFdf(xmlStream, fdfStream);
        }

        Console.WriteLine($"XML to FDF conversion completed: {fdfPath}");
    }
}