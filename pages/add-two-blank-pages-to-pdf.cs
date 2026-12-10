// Add Two Blank Pages to PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, appending two consecutive blank pages, and saving the
// modified document as DoubleBlank.pdf.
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
        const string outputPath = "DoubleBlank.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Append first blank page (pages are 1‑based, Add() appends at the end)
            doc.Pages.Add();

            // Append second blank page immediately after the first one
            doc.Pages.Add();

            // Save the modified document as DoubleBlank.pdf
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with two blank pages to '{outputPath}'.");
    }
}