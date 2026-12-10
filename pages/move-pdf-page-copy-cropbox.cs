// Move PDF Page and Copy CropBox
//
// Demonstrates how to move a page from one PDF to another, copy the CropBox from another page, and
// save the modified documents using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input file paths
        const string sourcePath = "source.pdf";
        const string destinationPath = "destination.pdf";

        // Output file paths (overwrites original files)
        const string sourceOutputPath = "source_modified.pdf";
        const string destinationOutputPath = "destination_modified.pdf";

        // Verify input files exist
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }
        if (!File.Exists(destinationPath))
        {
            Console.Error.WriteLine($"Destination file not found: {destinationPath}");
            return;
        }

        // Load both documents inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc = new Document(destinationPath))
        {
            // Ensure the source has at least 13 pages
            if (sourceDoc.Pages.Count < 13)
            {
                Console.Error.WriteLine("Source PDF must contain at least 13 pages.");
                return;
            }

            // Retrieve page 13's CropBox before any modifications
            Page page13 = sourceDoc.Pages[13]; // 1‑based indexing
            Aspose.Pdf.Rectangle cropBoxFromPage13 = new Aspose.Pdf.Rectangle(
                page13.CropBox.LLX,
                page13.CropBox.LLY,
                page13.CropBox.URX,
                page13.CropBox.URY);

            // Retrieve page 12 (the page to move)
            Page page12 = sourceDoc.Pages[12];

            // Remove page 12 from the source document
            sourceDoc.Pages.Delete(12);

            // Add the moved page to the destination document
            destDoc.Pages.Add(page12);

            // The moved page is now the last page in the destination document
            // (or you can keep a reference to page12 which is still valid)
            // Apply the CropBox from page 13 to the moved page
            page12.CropBox = cropBoxFromPage13;

            // Save both documents
            sourceDoc.Save(sourceOutputPath);      // Saves the source without page 12
            destDoc.Save(destinationOutputPath);   // Saves the destination with the moved page
        }

        Console.WriteLine("Page moved and CropBox copied successfully.");
    }
}