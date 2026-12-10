// Split PDF into Separate Page Files
//
// Loads a PDF, iterates through each page, creates a new document for the current page, and saves
// each page as an individual PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "SplitPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // Load the source PDF (Document implements IDisposable)
            using (Document src = new Document(inputPdf))
            {
                // Aspose.Pdf uses 1‑based page indexing
                for (int i = 1; i <= src.Pages.Count; i++)
                {
                    // Create a new PDF for the current page
                    using (Document single = new Document())
                    {
                        // Add the page from the source document
                        single.Pages.Add(src.Pages[i]);

                        // Build the output file name and save
                        string outPath = Path.Combine(outputDir, $"Page_{i}.pdf");
                        single.Save(outPath);
                        Console.WriteLine($"Saved page {i} → {outPath}");
                    }
                }
            }

            Console.WriteLine("Splitting complete.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}