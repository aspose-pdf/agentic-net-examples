// Move Page and Copy MediaBox Between PDFs
//
// Demonstrates how to move a page from one PDF to another while copying the MediaBox from a
// different page, then saving both documents.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input PDF files
        const string sourcePath = "source.pdf";      // PDF containing pages 9 and 34
        const string destPath   = "destination.pdf"; // PDF that will receive page 9

        // Output PDF files (overwrites original files)
        const string sourceOutput = "source.pdf";
        const string destOutput   = "destination.pdf";

        // Verify files exist
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }
        if (!File.Exists(destPath))
        {
            Console.Error.WriteLine($"Destination file not found: {destPath}");
            return;
        }

        // Load both documents inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc = new Document(destPath))
        {
            // Ensure the source has enough pages
            if (sourceDoc.Pages.Count < 34)
            {
                Console.Error.WriteLine("Source PDF does not contain at least 34 pages.");
                return;
            }

            // Retrieve page 34 first (MediaBox source)
            Page page34 = sourceDoc.Pages[34];

            // Retrieve page 9 (the page to move)
            Page page9 = sourceDoc.Pages[9];

            // Copy MediaBox from page 34 to page 9
            // Use fully qualified Aspose.Pdf.Rectangle to avoid ambiguity
            page9.MediaBox = new Aspose.Pdf.Rectangle(
                page34.MediaBox.LLX,
                page34.MediaBox.LLY,
                page34.MediaBox.URX,
                page34.MediaBox.URY);

            // Remove page 9 from the source document
            sourceDoc.Pages.Delete(9);

            // Add the modified page to the destination document
            destDoc.Pages.Add(page9);

            // Save both documents (PDF format)
            sourceDoc.Save(sourceOutput);
            destDoc.Save(destOutput);
        }

        Console.WriteLine("Page moved and MediaBox assigned successfully.");
    }
}