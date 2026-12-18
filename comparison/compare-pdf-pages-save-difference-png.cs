// Generate Difference Image Between PDF Pages
//
// Loads two PDF files, compares selected pages using Aspose.Pdf's GraphicalPdfComparer, and saves
// the visual difference as a PNG image.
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
        const string outputPng = "difference.png";

        // Validate input files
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
            // Choose pages to compare (1‑based indexing)
            int pageNumber1 = 1; // first page of first.pdf
            int pageNumber2 = 1; // first page of second.pdf

            // Ensure the requested pages exist
            if (pageNumber1 < 1 || pageNumber1 > doc1.Pages.Count ||
                pageNumber2 < 1 || pageNumber2 > doc2.Pages.Count)
            {
                Console.Error.WriteLine("Requested page number is out of range.");
                return;
            }

            // Configure the graphical comparer
            var comparer = new GraphicalPdfComparer
            {
                Resolution = new Resolution(150), // DPI
                Threshold = 0,                    // pixel difference threshold
                // Aspose.Pdf.Color expects its own type; convert from System.Drawing.Color
                Color = Aspose.Pdf.Color.FromRgb(System.Drawing.Color.Red)
            };

            // Perform graphical comparison and generate a PNG image
            using (ImagesDifference diff = comparer.GetDifference(doc1.Pages[pageNumber1], doc2.Pages[pageNumber2]))
            using (Bitmap dest = diff.GetDestinationImage())
            {
                dest.Save(outputPng, ImageFormat.Png);
            }
        }

        Console.WriteLine($"Difference image saved to '{outputPng}'.");
    }
}
