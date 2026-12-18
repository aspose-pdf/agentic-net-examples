// Generate PDF Difference Image (Red/White)
//
// Loads two PDF files, compares their first pages using Aspose.Pdf's graphical comparer, creates a
// red/white mask image highlighting differences, and saves the result as a PNG file.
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

        try
        {
            // Load the two PDF documents with deterministic disposal
            using (Document doc1 = new Document(pdfPath1))
            using (Document doc2 = new Document(pdfPath2))
            {
                // Configure the graphical comparer (resolution, threshold, colour)
                var comparer = new GraphicalPdfComparer
                {
                    Resolution = new Resolution(150), // DPI
                    Threshold = 0,
                    Color = Aspose.Pdf.Color.Red   // colour used for differences when rendering
                };

                // Compare the first pages of each document (adjust page index as needed)
                using (ImagesDifference diff = comparer.GetDifference(doc1.Pages[1], doc2.Pages[1]))
                {
                    // Generate a mask image: red = difference, white = identical
                    System.Drawing.Image diffImage = diff.DifferenceToImage(
                        Aspose.Pdf.Color.Red,
                        Aspose.Pdf.Color.White);

                    // Save the resulting image as PNG
                    diffImage.Save(outputPng, ImageFormat.Png);
                    diffImage.Dispose(); // release GDI+ resources
                }
            }

            Console.WriteLine($"Difference image saved to '{outputPng}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
