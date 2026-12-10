// Stamp PDF at Page Center Using PdfFileStamp
//
// Demonstrates loading a PDF, obtaining a specific page's dimensions, setting the stamp origin to
// the page's center, and applying a stamp to that page using the PdfFileStamp facade.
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
        const string outputPath = "stamped_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with the high‑level Document API to obtain page dimensions
        Document pdfDoc = new Document(inputPath);
        int pageNumber = 7; // target page (1‑based index)

        // Ensure the requested page exists
        if (pageNumber < 1 || pageNumber > pdfDoc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist in the document.");
            return;
        }

        // Retrieve page size (width and height) from the PageInfo object
        PageInfo pageInfo = pdfDoc.Pages[pageNumber].PageInfo;
        double pageWidth = pageInfo.Width;
        double pageHeight = pageInfo.Height;

        // Compute the centre of the page (convert to float for SetOrigin)
        float centerX = (float)(pageWidth / 2.0);
        float centerY = (float)(pageHeight / 2.0);

        // Use PdfFileStamp (facade API) together with a Stamp object
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            // Bind the target PDF (the document that will receive the stamp)
            fileStamp.BindPdf(inputPath);

            // Create and configure the Stamp that carries all positioning information
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();

            // For demonstration we bind the first page of the same PDF as the stamp content.
            // In real scenarios this could be an image, a logo, another PDF page, etc.
            stamp.BindPdf(inputPath, 1);

            // Position the stamp at the centre of the target page (float overload)
            stamp.SetOrigin(centerX, centerY);

            // Apply the stamp only to the desired page (page 7)
            stamp.Pages = new[] { pageNumber };

            // Add the configured stamp to the file stamp facade
            fileStamp.AddStamp(stamp);

            // Save the stamped PDF
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
