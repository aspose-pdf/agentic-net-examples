// Generate PNG Difference Image for Two PDFs
//
// Loads two PDF files, configures a GraphicalPdfComparer with 150 DPI resolution, compares the
// first pages, and saves the visual differences as a PNG image.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";
        const string diffImagePath = "diff.png";

        // Ensure both source PDFs exist before proceeding
        if (!File.Exists(pdfPath1))
        {
            Console.Error.WriteLine($"Source file not found: {pdfPath1}");
            return;
        }
        if (!File.Exists(pdfPath2))
        {
            Console.Error.WriteLine($"Source file not found: {pdfPath2}");
            return;
        }

        // Load the documents
        using (Document doc1 = new Document(pdfPath1))
        using (Document doc2 = new Document(pdfPath2))
        {
            // Configure the graphical comparer – Resolution expects a Resolution object
            var comparer = new GraphicalPdfComparer
            {
                Resolution = new Resolution(150), // DPI
                Threshold = 0.0,                 // No pixel‑percentage tolerance
                // Convert System.Drawing.Color to Aspose.Pdf.Color
                Color = Aspose.Pdf.Color.FromRgb(System.Drawing.Color.Red)
            };

            // For simplicity we compare the first page of each PDF.
            // If the PDFs have multiple pages you could loop over doc1.Pages.Count.
            using (ImagesDifference diff = comparer.GetDifference(doc1.Pages[1], doc2.Pages[1]))
            {
                // Render the pixel‑difference to a bitmap (diff colour on transparent background)
                using (Bitmap bitmap = diff.DifferenceToImage(
                    Aspose.Pdf.Color.FromRgb(System.Drawing.Color.Red),
                    Aspose.Pdf.Color.FromRgb(System.Drawing.Color.Transparent)))
                {
                    bitmap.Save(diffImagePath, ImageFormat.Png);
                }
            }
        }

        Console.WriteLine($"Difference image saved to '{diffImagePath}'.");
    }
}
