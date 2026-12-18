// Extract Destination Page Image from PDF Comparison
//
// Loads two PDF files, compares a specific page using GraphicalPdfComparer, retrieves the
// destination page image, and saves it as a PNG file.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";
        const string outputPng = "destination.png";

        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Load the two PDF documents inside using blocks for deterministic disposal
        using (Document doc1 = new Document(pdfPath1))
        using (Document doc2 = new Document(pdfPath2))
        {
            // GraphicalPdfComparer is the core API for graphical comparison (no Facades)
            var comparer = new GraphicalPdfComparer
            {
                // Optional: set resolution, colour and threshold as needed
                Resolution = new Aspose.Pdf.Devices.Resolution(150),
                Threshold = 0,
                Color = Aspose.Pdf.Color.Red
            };

            // Page numbers are 1‑based; pick the page you want to compare
            int pageNumber = 1;

            // Get the difference object for the selected pages
            using (ImagesDifference diff = comparer.GetDifference(doc1.Pages[pageNumber], doc2.Pages[pageNumber]))
            {
                // Retrieve the destination page image (System.Drawing.Image)
                using (System.Drawing.Image destImage = diff.GetDestinationImage())
                {
                    if (destImage != null)
                    {
                        // Save the image as PNG
                        destImage.Save(outputPng, ImageFormat.Png);
                        Console.WriteLine($"Destination image saved to '{outputPng}'.");
                    }
                    else
                    {
                        Console.WriteLine("No destination image was returned for the specified page.");
                    }
                }
            }
        }
    }
}
