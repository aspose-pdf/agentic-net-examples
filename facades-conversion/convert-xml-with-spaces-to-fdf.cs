// Convert XML to FDF with Spaces in File Path
//
// Demonstrates using Aspose.Pdf.Facades.FormDataConverter to convert an XML file whose name
// contains spaces into an FDF file, handling file paths safely.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths to the XML input and FDF output. Filenames contain spaces.
        string xmlPath = Path.Combine(Environment.CurrentDirectory, "input data.xml");
        string fdfPath = Path.Combine(Environment.CurrentDirectory, "output data.fdf");

        // Ensure the XML file exists before attempting conversion.
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // ConvertXmlToFdf is a static method; call it on the type, not on an instance.
        using (FileStream xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read))
        using (FileStream fdfStream = new FileStream(fdfPath, FileMode.Create, FileAccess.Write))
        {
            FormDataConverter.ConvertXmlToFdf(xmlStream, fdfStream);
        }

        Console.WriteLine($"Conversion completed. FDF saved to: {fdfPath}");
    }
}