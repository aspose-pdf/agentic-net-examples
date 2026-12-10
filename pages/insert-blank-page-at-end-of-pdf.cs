// Insert Blank Page at End of PDF
//
// Shows how to load an existing PDF, add a new blank page at the end of the document, and save the
// updated file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_with_break.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Insert a new blank page at the end of the document.
            // Aspose.Pdf uses 1‑based indexing, but Add() appends after the last page.
            doc.Pages.Add();

            // Save the modified PDF. No SaveOptions needed because we are saving as PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page break inserted and saved to '{outputPath}'.");
    }
}