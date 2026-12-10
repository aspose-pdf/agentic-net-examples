// Convert DJVU Image to PDF
//
// Demonstrates loading a DJVU file with DjvuLoadOptions and saving it as a PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.djvu";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the DJVU image using DjvuLoadOptions
        DjvuLoadOptions loadOptions = new DjvuLoadOptions();

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath, loadOptions))
        {
            // Save the document as PDF (default format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Conversion completed: '{inputPath}' → '{outputPath}'");
    }
}