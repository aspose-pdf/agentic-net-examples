// Insert Empty Page, Copy ArtBox, and Delete Source Page
//
// Demonstrates how to insert a blank page at a specific position, copy the ArtBox from another page
// to the new page, and then remove the original source page, saving the PDF after each operation.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string insertedOutputPath = "output_inserted.pdf";
        const string finalOutputPath = "output_final.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the original PDF
        using (Document doc = new Document(inputPath))
        {
            // Insert an empty page at index 4 (1‑based indexing).
            // The overload without a Page argument creates a blank page automatically.
            doc.Pages.Insert(4);

            // After insertion, the original page 37 becomes page 38.
            // Copy its ArtBox to the newly inserted page (page 4).
            Aspose.Pdf.Rectangle sourceArtBox = doc.Pages[38].ArtBox;
            doc.Pages[4].ArtBox = new Aspose.Pdf.Rectangle(
                sourceArtBox.LLX, sourceArtBox.LLY,
                sourceArtBox.URX, sourceArtBox.URY);

            // Save the PDF after insertion (before deletion)
            doc.Save(insertedOutputPath);
            Console.WriteLine($"Inserted page saved to '{insertedOutputPath}'.");

            // Delete the original source page (now at index 38)
            doc.Pages.Delete(38);

            // Save the final PDF after deletion
            doc.Save(finalOutputPath);
            Console.WriteLine($"Final PDF saved to '{finalOutputPath}'.");
        }
    }
}
