// Copy ArtBox from Page 12 to a New Page and Extract Page 12
//
// Demonstrates how to extract page 12 to a separate PDF, add an empty page at the end of the
// original document, copy the original page's ArtBox to the new page, delete the original page, and
// save both PDFs.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath          = "input.pdf";
        const string outputModifiedPath = "modified.pdf";
        const string outputPage12Path   = "page12_extracted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 12 pages (1‑based indexing)
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("Document does not contain page 12.");
                return;
            }

            // Get page 12 and its ArtBox
            Page page12 = doc.Pages[12];
            Aspose.Pdf.Rectangle artBox12 = page12.ArtBox;

            // Extract page 12 to a separate PDF before deletion
            using (Document page12Doc = new Document())
            {
                page12Doc.Pages.Add(page12);
                page12Doc.Save(outputPage12Path);
            }

            // Add an empty page at the end of the original document
            Page newPage = doc.Pages.Add();

            // Copy the ArtBox from page 12 to the new empty page
            newPage.ArtBox = new Aspose.Pdf.Rectangle(
                artBox12.LLX,
                artBox12.LLY,
                artBox12.URX,
                artBox12.URY);

            // Delete the original page 12
            doc.Pages.Delete(12);

            // Save the modified PDF
            doc.Save(outputModifiedPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputModifiedPath}'.");
        Console.WriteLine($"Extracted page 12 saved to '{outputPage12Path}'.");
    }
}