// Append An Empty Page Copy Its Artbox Bleedbox Cropbox Mediabox And Trimbox From Page 15 And Save
// The Pdf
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the source PDF has at least 15 pages
            if (doc.Pages.Count < 15)
            {
                Console.Error.WriteLine("The document does not contain page 15.");
                return;
            }

            // Retrieve page 15 (1‑based indexing)
            Page sourcePage = doc.Pages[15];

            // Append a new empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Helper to clone a rectangle (Aspose.Pdf.Rectangle)
            Aspose.Pdf.Rectangle CloneRect(Aspose.Pdf.Rectangle rect) =>
                new Aspose.Pdf.Rectangle(rect.LLX, rect.LLY, rect.URX, rect.URY);

            // Copy the box definitions from page 15 to the new page
            newPage.ArtBox   = CloneRect(sourcePage.ArtBox);
            newPage.BleedBox = CloneRect(sourcePage.BleedBox);
            newPage.CropBox  = CloneRect(sourcePage.CropBox);
            newPage.MediaBox = CloneRect(sourcePage.MediaBox);
            newPage.TrimBox  = CloneRect(sourcePage.TrimBox);

            // Save the modified PDF (still inside the using block)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with appended page: {outputPath}");
    }
}