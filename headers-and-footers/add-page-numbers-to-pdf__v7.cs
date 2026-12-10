// Add Page Numbers to PDF
//
// Demonstrates how to load a PDF, create a PageNumberStamp with a custom format, and apply it to
// each page as a footer using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Create a PageNumberStamp with the required settings.
            PageNumberStamp pageNumberStamp = new PageNumberStamp
            {
                Format               = "Page {0}",
                BottomMargin         = 30,
                HorizontalAlignment  = HorizontalAlignment.Left
            };

            // Aspose.Pdf uses 1‑based page indexing. Add the stamp to each page.
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                doc.Pages[i].AddStamp(pageNumberStamp);
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with page numbers to '{outputPath}'.");
    }
}