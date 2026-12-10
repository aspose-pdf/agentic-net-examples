// Insert Empty Page with Same CropBox and MediaBox as Page 5
//
// Demonstrates how to add a new blank page to a PDF and copy the CropBox and MediaBox dimensions
// from an existing page (page 5) before saving the document.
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

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the source document has at least 5 pages
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document must contain at least 5 pages.");
                return;
            }

            // Insert a new empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Retrieve page 5 (1‑based indexing)
            Page sourcePage = doc.Pages[5];

            // Copy CropBox and MediaBox from page 5 to the new page
            // Use fully qualified Rectangle to avoid ambiguity with System.Drawing
            Aspose.Pdf.Rectangle cropBox  = sourcePage.CropBox;
            Aspose.Pdf.Rectangle mediaBox = sourcePage.MediaBox;

            newPage.CropBox  = new Aspose.Pdf.Rectangle(cropBox.LLX, cropBox.LLY, cropBox.URX, cropBox.URY);
            newPage.MediaBox = new Aspose.Pdf.Rectangle(mediaBox.LLX, mediaBox.LLY, mediaBox.URX, mediaBox.URY);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with new page to '{outputPath}'.");
    }
}