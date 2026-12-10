// Add Three Blank Pages to PDF
//
// Demonstrates loading an existing PDF, inserting three empty pages, and saving the result as a new
// file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "TripleBlank.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add three blank pages. Each call to Pages.Add() creates a new empty page.
            doc.Pages.Add();
            doc.Pages.Add();
            doc.Pages.Add();

            // Save the modified document. Document.Save(string) always writes PDF,
            // regardless of the file extension, which is appropriate here.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with three blank pages as '{outputPath}'.");
    }
}