// Compute Average Horizontal DPI of Images in a PDF
//
// Loads a PDF, extracts all ImagePlacement objects, calculates the average horizontal DPI of the
// embedded images, and writes a summary report to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // ImagePlacement resides in this namespace

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "summary.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            List<double> horizontalDpis = new List<double>();

            // Pages are 1‑based in Aspose.Pdf
            for (int pageIndex = 1; pageIndex <= pdfDoc.Pages.Count; pageIndex++)
            {
                Page page = pdfDoc.Pages[pageIndex];

                // Use ImagePlacementAbsorber to collect all image placements on the page
                var absorber = new ImagePlacementAbsorber();
                page.Accept(absorber);

                foreach (ImagePlacement placement in absorber.ImagePlacements)
                {
                    // Resolution.X holds the horizontal DPI (Resolution.Y is vertical DPI)
                    double hDpi = placement.Resolution?.X ?? 0;
                    if (hDpi > 0)
                    {
                        horizontalDpis.Add(hDpi);
                    }
                }
            }

            // Compute average horizontal DPI
            double averageDpi = 0;
            int imageCount = horizontalDpis.Count;
            if (imageCount > 0)
            {
                double sum = 0;
                foreach (double dpi in horizontalDpis)
                {
                    sum += dpi;
                }
                averageDpi = sum / imageCount;
            }

            // Write summary to a text file
            using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
            {
                writer.WriteLine($"Total images found: {imageCount}");
                writer.WriteLine($"Average horizontal DPI: {averageDpi:F2}");
            }

            Console.WriteLine($"Summary written to '{outputTxtPath}'.");
        }
    }
}
