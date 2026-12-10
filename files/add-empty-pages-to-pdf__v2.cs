// Add Empty Pages to PDF Document
//
// Shows how to load an existing PDF with Aspose.Pdf, insert three blank pages, and save the
// modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add three empty pages to the document
            doc.Pages.Add(); // first empty page
            doc.Pages.Add(); // second empty page
            doc.Pages.Add(); // third empty page

            // Save the modified document as a PDF (default format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with three added pages to '{outputPath}'.");
    }
}