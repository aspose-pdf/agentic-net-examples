// Extract Page 3 from PDF and Save as New PDF
//
// Demonstrates how to load a PDF with Aspose.Pdf, extract the third page, and save it as a separate
// PDF file.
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
        const string outputPath = "page3.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load source PDF and create an empty target PDF
            using (Document source = new Document(inputPath))
            using (Document target = new Document())
            {
                // Remove the default empty page that a new Document contains
                if (target.Pages.Count > 0)
                    target.Pages.Delete(1);

                // Aspose.Pdf uses 1‑based page indexing
                if (source.Pages.Count >= 3)
                {
                    // Add page 3 from the source to the target
                    target.Pages.Add(source.Pages[3]);

                    // Save the new PDF containing only page 3
                    target.Save(outputPath);
                    Console.WriteLine($"Page 3 extracted to '{outputPath}'.");
                }
                else
                {
                    Console.Error.WriteLine("Source PDF does not have a third page.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}