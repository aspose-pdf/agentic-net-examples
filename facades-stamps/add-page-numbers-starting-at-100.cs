// Add Page Numbers Starting at 100 to PDF
//
// Shows how to bind a PDF with PdfFileStamp, optionally select pages, add a page number stamp that
// starts at 100, and save the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF path (must exist)
        const string inputPath = "input.pdf";
        // Output PDF path
        const string outputPath = "numStart100.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create a PdfFileStamp instance and bind the target PDF
        using (PdfFileStamp stamp = new PdfFileStamp())
        {
            stamp.BindPdf(inputPath);

            // Optional: specify which pages should receive the stamp.
            // If you want all pages, you can omit this assignment.
            // Example for pages 1, 2 and 3:
            // stamp.Pages = new[] { 1, 2, 3 };

            // Add a page number stamp.
            //   - "{0}" will be replaced by the page number.
            //   - Starting number is 100.
            //   - The third argument is the Y‑position (float). 0f places it at the top margin.
            stamp.AddPageNumber("{0}", 100, 0f);

            // Save the stamped PDF
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
