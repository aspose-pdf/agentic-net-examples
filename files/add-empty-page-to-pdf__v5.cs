// Add Empty Page to PDF and Save
//
// Demonstrates loading an existing PDF, appending a blank page, and saving the result to a new file
// using Aspose.Pdf.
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
        const string outputPath = "output_with_empty_page.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new empty page at the end of the document
            // Pages collection is 1‑based; Add() appends a new page
            doc.Pages.Add();

            // Save the modified document to a different file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with added empty page to '{outputPath}'.");
    }
}