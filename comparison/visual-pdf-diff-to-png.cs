// Create Visual Diff PNG Between Two PDFs
//
// Loads two PDF files, configures GraphicalPdfComparer with a 0.1 threshold, and generates a PNG
// image highlighting visual differences on the first page.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;
using Aspose.Pdf.Devices; // for Resolution

class Program
{
    static void Main()
    {
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";
        const string diffPath = "diff.png";

        // Verify that both source PDFs exist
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

        // Load the documents inside using blocks to ensure proper disposal
        using (Document doc1 = new Document(pdfPath1))
        using (Document doc2 = new Document(pdfPath2))
        {
            // Initialise the graphical comparer and configure its options
            var comparer = new GraphicalPdfComparer
            {
                Threshold = 0.1, // percent of changed pixels to ignore
                // Convert System.Drawing.Color to Aspose.Pdf.Color via FromRgb
                Color = Aspose.Pdf.Color.FromRgb(System.Drawing.Color.Red),
                Resolution = new Resolution(150) // optional – higher resolution gives finer diff
            };

            // Generate a PNG image that shows the visual differences between the first pages
            // of the two PDFs. ComparePagesToImage writes the image directly to the supplied path.
            comparer.ComparePagesToImage(doc1.Pages[1], doc2.Pages[1], diffPath);
        }

        Console.WriteLine($"Diff image saved to '{diffPath}'.");
    }
}
