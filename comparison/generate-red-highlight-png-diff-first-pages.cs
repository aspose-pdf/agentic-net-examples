// Generate Red-Highlight Diff Image for PDF Pages
//
// Loads two PDF files, compares their first pages using GraphicalPdfComparer, and saves a PNG image
// that highlights differences in red.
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

        // Verify that both source PDFs exist.
        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Load the documents (they are disposed automatically by the using block).
        using (Document doc1 = new Document(pdfPath1))
        using (Document doc2 = new Document(pdfPath2))
        {
            // Configure the graphical comparer – red colour for differences.
            var comparer = new GraphicalPdfComparer
            {
                Color = Color.Red // highlight colour
                // You can also set Resolution, Threshold, etc., if needed.
            };

            // Compare the first pages and write the diff as a PNG image.
            comparer.ComparePagesToImage(doc1.Pages[1], doc2.Pages[1], diffImagePath);
        }

        Console.WriteLine($"Diff image created at '{diffImagePath}'.");
    }
}
