// Extract Every Third Page from a PDF
//
// Shows how to iterate through a PDF, copy each third page into a new document, and save the
// resulting PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "every_third_page.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the source PDF and create an empty target PDF.
        using (Document source = new Document(inputPath))
        using (Document target = new Document())
        {
            // Aspose.Pdf uses 1‑based page indexing.
            // Loop through the source pages, stepping by 3 to pick every third page.
            for (int i = 1; i <= source.Pages.Count; i += 3)
            {
                // Add a copy of the current page to the target document.
                target.Pages.Add(source.Pages[i]);
            }

            // Save the new document as a PDF.
            target.Save(outputPath);
        }

        Console.WriteLine($"Created PDF with every third page: {outputPath}");
    }
}