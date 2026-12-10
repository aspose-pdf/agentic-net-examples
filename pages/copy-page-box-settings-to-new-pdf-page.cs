// Copy Page Box Settings to New PDF Page
//
// Creates a PDF, sets custom MediaBox, CropBox, TrimBox, BleedBox and ArtBox on the first page,
// copies those box definitions to a second empty page, and saves the document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths
        const string outputPath = "output.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add first page (source) and set custom box values for demonstration
            // Page indices are 1‑based in Aspose.Pdf
            Page sourcePage = doc.Pages.Add();

            // Example: set non‑default rectangles (values in points)
            sourcePage.MediaBox = new Aspose.Pdf.Rectangle(0, 0, 595, 842);      // A4 size
            sourcePage.CropBox  = new Aspose.Pdf.Rectangle(10, 10, 585, 832);
            sourcePage.TrimBox  = new Aspose.Pdf.Rectangle(20, 20, 575, 822);
            sourcePage.BleedBox = new Aspose.Pdf.Rectangle(30, 30, 565, 812);
            sourcePage.ArtBox   = new Aspose.Pdf.Rectangle(40, 40, 555, 802);

            // Add second page (empty) that will receive the box settings from page 1
            Page targetPage = doc.Pages.Add();

            // Copy the box definitions from the source page to the target page
            targetPage.MediaBox = sourcePage.MediaBox;
            targetPage.CropBox  = sourcePage.CropBox;
            targetPage.TrimBox  = sourcePage.TrimBox;
            targetPage.BleedBox = sourcePage.BleedBox;
            targetPage.ArtBox   = sourcePage.ArtBox;

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created and saved to '{Path.GetFullPath(outputPath)}'.");
    }
}