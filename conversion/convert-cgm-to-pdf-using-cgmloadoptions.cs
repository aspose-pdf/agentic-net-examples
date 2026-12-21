// Convert CGM to PDF using CgmLoadOptions
//
// Demonstrates loading a CGM file with CgmLoadOptions and saving it as a PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.cgm";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the CGM file with CgmLoadOptions (CGM is input‑only)
        CgmLoadOptions loadOptions = new CgmLoadOptions();

        // Use a using block to ensure the Document is disposed properly
        using (Document doc = new Document(inputPath, loadOptions))
        {
            // Save the loaded document as PDF (default format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"CGM successfully converted to PDF: {outputPath}");
    }
}