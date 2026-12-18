// Create PNG Diff of Two PDFs Using GraphicalPdfComparer
//
// Loads two PDF files, compares their first pages with Aspose.Pdf's GraphicalPdfComparer (using a
// green highlight), and saves the visual difference as a PNG image.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;

class Program
{
    static void Main()
    {
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";
        const string diffImagePath = "diff.png";

        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        using (Document doc1 = new Document(pdfPath1))
        using (Document doc2 = new Document(pdfPath2))
        {
            var comparer = new GraphicalPdfComparer
            {
                Color = Aspose.Pdf.Color.Green,
                // optional settings:
                // Resolution = new Aspose.Pdf.Devices.Resolution(150),
                // Threshold = 0
            };

            // Generate a visual pixel‑by‑pixel diff for the first page and save it as PNG
            comparer.ComparePagesToImage(doc1.Pages[1], doc2.Pages[1], diffImagePath);
        }

        Console.WriteLine($"Diff image saved to '{diffImagePath}'.");
    }
}
