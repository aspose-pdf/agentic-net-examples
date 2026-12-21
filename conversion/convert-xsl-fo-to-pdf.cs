// Convert XSL‑FO XML to PDF using Aspose.Pdf
//
// Demonstrates loading an XSL‑FO file with default XslFoLoadOptions and saving it as a PDF using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.xml";   // XSL‑FO source file
        const string outputPath = "output.pdf";  // Resulting PDF file

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the XSL‑FO XML using default XslFoLoadOptions and convert to PDF
        using (Document doc = new Document(inputPath, new XslFoLoadOptions()))
        {
            // Save the document as PDF (default format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}