// Apply Half-Size Stamp to Specific PDF Page
//
// Demonstrates loading a PDF, retrieving page 39 dimensions, creating a stamp sized to half the
// page, centering it on that page, and saving the stamped document.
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

        // Retrieve dimensions of page 39
        double pageWidth, pageHeight;
        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 39)
            {
                Console.Error.WriteLine("PDF contains fewer than 39 pages.");
                return;
            }

            Page page = doc.Pages[39];
            pageWidth = page.PageInfo.Width;
            pageHeight = page.PageInfo.Height;
        }

        // Create a Stamp object that will be applied to page 39
        // Here we bind the first page of the same PDF as the stamp content – you can bind any PDF, image or text.
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindPdf(inputPath, 1); // use page 1 of the source PDF as the stamp content

        // Set the stamp size to half of the target page dimensions (float parameters required)
        stamp.SetImageSize((float)(pageWidth / 2), (float)(pageHeight / 2));

        // Center the stamp on the target page (float parameters required)
        double posX = (pageWidth - pageWidth / 2) / 2;
        double posY = (pageHeight - pageHeight / 2) / 2;
        stamp.SetOrigin((float)posX, (float)posY);

        // Apply the stamp only to page 39
        stamp.Pages = new[] { 39 };
        stamp.IsBackground = false; // place stamp over existing content

        // Apply the stamp to the PDF using PdfFileStamp
        using (PdfFileStamp pdfFileStamp = new PdfFileStamp())
        {
            pdfFileStamp.BindPdf(inputPath);
            pdfFileStamp.AddStamp(stamp);
            pdfFileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
