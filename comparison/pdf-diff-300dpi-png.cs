// Create PDF Page Difference Image at 300 DPI
//
// Loads two PDF files, configures GraphicalPdfComparer to use a 300 DPI resolution, generates a
// visual diff of the first pages, and saves the result as a PNG image.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;
using Aspose.Pdf.Devices; // for Resolution struct

class Program
{
    static void Main()
    {
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";
        const string diffImagePath = "diff.png";

        // Verify input files exist
        if (!File.Exists(pdfPath1))
        {
            Console.Error.WriteLine($"File not found: {pdfPath1}");
            return;
        }
        if (!File.Exists(pdfPath2))
        {
            Console.Error.WriteLine($"File not found: {pdfPath2}");
            return;
        }

        // Load both PDFs inside using blocks for deterministic disposal
        using (Document doc1 = new Document(pdfPath1))
        using (Document doc2 = new Document(pdfPath2))
        {
            // Create the comparer and set the desired resolution (DPI)
            var comparer = new GraphicalPdfComparer
            {
                // 300 DPI provides high‑quality diff images
                Resolution = new Resolution(300),
                // Highlight colour for differences – Aspose.Pdf.Color is required
                Color = Aspose.Pdf.Color.FromRgb(System.Drawing.Color.Red),
                // Threshold can be tuned; 0 means any pixel change is reported
                Threshold = 0
            };

            // Compare the first pages of the two documents and obtain an ImagesDifference object
            using (ImagesDifference diff = comparer.GetDifference(doc1.Pages[1], doc2.Pages[1]))
            {
                // Render the visual difference to a bitmap (diff colour = Red, background = Transparent)
                using (Bitmap bitmap = diff.DifferenceToImage(
                    Aspose.Pdf.Color.FromRgb(System.Drawing.Color.Red),
                    Aspose.Pdf.Color.FromRgb(System.Drawing.Color.Transparent)))
                {
                    // Save the bitmap as PNG
                    bitmap.Save(diffImagePath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Diff image saved to '{diffImagePath}'.");
        }
    }
}
