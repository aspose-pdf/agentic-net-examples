// Add Empty Pages to PDF Document
//
// Demonstrates loading an existing PDF with Aspose.Pdf, appending two blank pages, and saving the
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Add two empty pages at the end of the document
            doc.Pages.Add(); // first empty page
            doc.Pages.Add(); // second empty page

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with two added pages to '{outputPath}'.");
    }
}