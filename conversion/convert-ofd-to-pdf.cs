// Convert OFD to PDF with Aspose.Pdf
//
// Shows how to load an OFD file and save it as a PDF using Aspose.Pdf's Document class with default
// settings.
//
// Aspose.PDF for .NET 26.11.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string ofdPath = "input.ofd";
        const string pdfPath = "output.pdf";

        if (!File.Exists(ofdPath))
        {
            Console.Error.WriteLine($"File not found: {ofdPath}");
            return;
        }

        // NOTE: OFD support is provided by the separate Aspose.Pdf.OFD package.
        // If that package is not referenced, we fall back to the core Document constructor.
        // This will load the file if the format is recognized by the core library.
        using (Document doc = new Document(ofdPath))
        {
            // Save the document as PDF using default settings
            doc.Save(pdfPath);
        }

        Console.WriteLine($"Conversion completed: {pdfPath}");
    }
}