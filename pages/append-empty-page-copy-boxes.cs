// Append Empty Page and Copy Box Settings from Page 14
//
// Demonstrates how to add a new blank page to a PDF, copy the ArtBox, BleedBox, CropBox, MediaBox,
// and TrimBox from an existing page, and save the updated document using Aspose.Pdf.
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

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 14 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 14)
            {
                Console.Error.WriteLine("The document does not contain page 14.");
                return;
            }

            // Source page from which to copy the box definitions
            Page sourcePage = doc.Pages[14];

            // Append a new empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Copy ArtBox, BleedBox, CropBox, MediaBox and TrimBox from page 14
            // Use fully qualified Aspose.Pdf.Rectangle to avoid ambiguity with System.Drawing.Rectangle
            newPage.ArtBox   = new Aspose.Pdf.Rectangle(
                                   sourcePage.ArtBox.LLX,
                                   sourcePage.ArtBox.LLY,
                                   sourcePage.ArtBox.URX,
                                   sourcePage.ArtBox.URY);

            newPage.BleedBox = new Aspose.Pdf.Rectangle(
                                   sourcePage.BleedBox.LLX,
                                   sourcePage.BleedBox.LLY,
                                   sourcePage.BleedBox.URX,
                                   sourcePage.BleedBox.URY);

            newPage.CropBox  = new Aspose.Pdf.Rectangle(
                                   sourcePage.CropBox.LLX,
                                   sourcePage.CropBox.LLY,
                                   sourcePage.CropBox.URX,
                                   sourcePage.CropBox.URY);

            newPage.MediaBox = new Aspose.Pdf.Rectangle(
                                   sourcePage.MediaBox.LLX,
                                   sourcePage.MediaBox.LLY,
                                   sourcePage.MediaBox.URX,
                                   sourcePage.MediaBox.URY);

            newPage.TrimBox  = new Aspose.Pdf.Rectangle(
                                   sourcePage.TrimBox.LLX,
                                   sourcePage.TrimBox.LLY,
                                   sourcePage.TrimBox.URX,
                                   sourcePage.TrimBox.URY);

            // Save the modified PDF; the Document.Save(string) writes PDF regardless of extension
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}