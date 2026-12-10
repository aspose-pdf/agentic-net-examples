// Extract Pages 2‑5 and Insert Page Break
//
// Shows how to extract a range of pages from a PDF, add a blank page as a page break, and save the
// resulting document using Aspose.Pdf.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open source PDF
        using (Document sourceDoc = new Document(inputPath))
        {
            // Create a new PDF to hold the extracted pages and the page break
            using (Document resultDoc = new Document())
            {
                // Extract pages 2 through 5 (1‑based indexing)
                // Ensure we don't exceed the source page count
                int lastPage = Math.Min(5, sourceDoc.Pages.Count);
                for (int i = 2; i <= lastPage; i++)
                {
                    // Add a copy of each page to the result document
                    resultDoc.Pages.Add(sourceDoc.Pages[i]);
                }

                // Insert a page break by adding an empty page
                resultDoc.Pages.Add(); // adds a blank page at the end

                // Save the resulting PDF
                resultDoc.Save(outputPath);
            }
        }

        Console.WriteLine($"Pages 2‑5 extracted with a page break saved to '{outputPath}'.");
    }
}