// Read Total Page Count from PDF
//
// Shows how to load a PDF with Aspose.Pdf and retrieve the total number of pages without saving the
// document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; the Pages.Count property gives the total number of pages
            int pageCount = doc.Pages.Count;
            Console.WriteLine($"Total pages: {pageCount}");
        }
    }
}