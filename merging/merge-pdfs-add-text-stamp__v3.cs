// Merge PDFs and Add Text Stamp to First Page
//
// Demonstrates loading two PDF files, merging them by appending pages, adding a centered text stamp
// to the first page, and saving the resulting document.
//
// Aspose.PDF for .NET 26.11.0 example (Merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for TextStamp and alignment enums

class Program
{
    static void Main()
    {
        // Input PDF file paths
        const string firstPdfPath  = "first.pdf";
        const string secondPdfPath = "second.pdf";
        // Output PDF file path
        const string outputPdfPath = "merged_with_stamp.pdf";

        // Verify that input files exist
        if (!File.Exists(firstPdfPath))
        {
            Console.Error.WriteLine($"File not found: {firstPdfPath}");
            return;
        }
        if (!File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine($"File not found: {secondPdfPath}");
            return;
        }

        // Merge PDFs and add a text stamp on the first page
        // Both Document objects are wrapped in using blocks for deterministic disposal
        using (Document target = new Document(firstPdfPath))
        using (Document source = new Document(secondPdfPath))
        {
            // Append all pages from the source document to the target document
            target.Pages.Add(source.Pages);

            // Create a text stamp
            TextStamp stamp = new TextStamp("Merged Document");
            // Center the stamp horizontally and place it near the top of the page
            stamp.HorizontalAlignment = HorizontalAlignment.Center;
            stamp.VerticalAlignment   = VerticalAlignment.Top;
            // Use XIndent/YIndent for positioning instead of the non‑existent Margin property
            stamp.XIndent = 0;   // no horizontal offset
            stamp.YIndent = 10;  // 10 points offset from the top edge

            // Aspose.Pdf uses 1‑based page indexing; page 1 is the first page
            Page firstPage = target.Pages[1];
            // Add the stamp to the first page
            firstPage.AddStamp(stamp);

            // Save the merged PDF with the stamp
            target.Save(outputPdfPath);
        }

        Console.WriteLine($"Merged PDF saved to '{outputPdfPath}'.");
    }
}
