// Apply Sized Image Stamp to a PDF Page
//
// Loads a PDF, computes half the page width and a quarter of the page height for page 34, creates
// an image stamp of that size, and saves the document with the stamp applied.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const int pageNumber = 34;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the document to obtain the original page dimensions
        Document doc = new Document(inputPath);
        if (pageNumber < 1 || pageNumber > doc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist in the document (pages: {doc.Pages.Count}).");
            return;
        }

        Page targetPage = doc.Pages[pageNumber];
        double originalWidth = targetPage.PageInfo.Width;
        double originalHeight = targetPage.PageInfo.Height;

        // Desired stamp size: half the width and a quarter of the height
        // SetImageSize expects float values, so cast accordingly.
        float stampWidth = (float)(originalWidth / 2.0);
        float stampHeight = (float)(originalHeight / 4.0);

        // Fully‑qualify the Stamp type to avoid ambiguity between
        // Aspose.Pdf.Stamp and Aspose.Pdf.Facades.Stamp.
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindPdf(inputPath, pageNumber); // source PDF page for the stamp
        stamp.SetImageSize(stampWidth, stampHeight); // set the stamp size (float overload)
        stamp.Pages = new[] { pageNumber }; // apply only to the required page
        stamp.IsBackground = false; // place the stamp in front of existing content

        // Apply the stamp using PdfFileStamp (Facades API)
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);
            fileStamp.AddStamp(stamp); // AddStamp takes a single Stamp argument
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamp applied to page {pageNumber} and saved to '{outputPath}'.");
    }
}
