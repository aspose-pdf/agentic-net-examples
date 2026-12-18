// Create PNG Diff of Two PDFs with Blue Highlight
//
// Loads two PDF files, compares their first pages using Aspose.Pdf's GraphicalPdfComparer with a
// blue highlight color, and saves the visual differences as a PNG image.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;
using Aspose.Pdf.Devices; // for Resolution if needed

class Program
{
    static void Main()
    {
        const string firstPdfPath = "first.pdf";
        const string secondPdfPath = "second.pdf";
        const string diffImagePath = "diff.png";

        // Verify input files exist
        if (!File.Exists(firstPdfPath))
        {
            Console.Error.WriteLine($"File not found: {firstPdfPath}");
            return;
        }
        if (!File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine($"File not found: {secondPdfPath}");
            return;
        }

        // Load the PDFs
        using (Document doc1 = new Document(firstPdfPath))
        using (Document doc2 = new Document(secondPdfPath))
        {
            // Create the graphical comparer and set the highlight colour to blue
            var comparer = new GraphicalPdfComparer
            {
                Color = Color.Blue,
                // Optional settings:
                // Resolution = new Resolution(150),
                // Threshold = 0.0
            };

            // Compare the first pages and write the visual diff directly to a PNG file
            comparer.ComparePagesToImage(doc1.Pages[1], doc2.Pages[1], diffImagePath);
        }

        Console.WriteLine($"Diff image saved to '{diffImagePath}'.");
    }
}
