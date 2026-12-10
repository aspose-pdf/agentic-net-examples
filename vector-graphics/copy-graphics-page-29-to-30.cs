// Copy Graphics from One PDF Page to Another
//
// Demonstrates loading a PDF, extracting the graphic operators from page 29 and adding them to page
// 30, then saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // for Operator class

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            // Ensure the source and target pages exist
            if (doc.Pages.Count < 30)
            {
                Console.Error.WriteLine("The document must contain at least 30 pages.");
                return;
            }

            // Page 29: source page whose graphics we want to copy
            Page sourcePage = doc.Pages[29];
            // Page 30: destination page
            Page targetPage = doc.Pages[30];

            // Copy all content operators from the source page to the target page.
            // The Operator class does not expose a Clone method, so we add the existing
            // operator instances directly. This does not remove them from the source page
            // and effectively reproduces the visual content on the target page.
            foreach (Operator op in sourcePage.Contents)
            {
                targetPage.Contents.Add(op);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics from page 29 moved to page 30 and saved as '{outputPath}'.");
    }
}
