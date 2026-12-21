// Convert XPS Document to PDF
//
// Demonstrates loading an XPS file with XpsLoadOptions and saving it as a PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.xps";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the XPS file with XpsLoadOptions
        using (Document doc = new Document(inputPath, new XpsLoadOptions()))
        {
            // Save the document as PDF (default format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"XPS successfully converted to PDF: '{outputPath}'");
    }
}