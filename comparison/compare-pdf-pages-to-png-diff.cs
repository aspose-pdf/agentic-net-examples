// Generate Visual PDF Difference Image with Custom Threshold and Color
//
// Loads two PDFs, configures a GraphicalPdfComparer with a 5% pixel change threshold, custom green
// highlight color, and 150 DPI resolution, then creates a visual diff of the first page and saves
// it as a PNG image.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;
using Aspose.Pdf.Devices; // for Resolution
using System.Drawing.Imaging; // for ImageFormat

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

        // Load the PDFs inside using blocks for deterministic disposal
        using (Document doc1 = new Document(pdfPath1))
        using (Document doc2 = new Document(pdfPath2))
        {
            // Create the graphical comparer and configure it
            var comparer = new GraphicalPdfComparer
            {
                Threshold = 0.05,                                   // percent of changed pixels to ignore
                Color = Color.FromRgb(0.0, 1.0, 0.0),               // highlight colour (green)
                Resolution = new Resolution(150)                    // DPI for rendering
            };

            // Generate a pixel‑level visual diff for the first page and save as PNG
            using (ImagesDifference diff = comparer.GetDifference(doc1.Pages[1], doc2.Pages[1]))
            using (var bitmap = diff.GetDestinationImage()) // System.Drawing.Bitmap
            {
                bitmap.Save(diffImagePath, ImageFormat.Png);
            }
        }

        Console.WriteLine($"Comparison image saved to '{diffImagePath}'.");
    }
}
