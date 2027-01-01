// Add Header Image to PDF Using PdfFileStamp
//
// Demonstrates how to bind a PDF, create an image stamp from a FileStream, position it as a header
// with a top margin, and save the stamped document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string outputPdf  = "output.pdf";
        const string bannerPath = "banner.jpg";
        const int    topMargin  = 30; // points from top edge

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(bannerPath))
        {
            Console.Error.WriteLine($"Banner image not found: {bannerPath}");
            return;
        }

        // Load the PDF to obtain page dimensions (all pages are assumed to have the same size).
        Document doc = new Document(inputPdf);
        Page firstPage = doc.Pages[1];
        // PageInfo.Height returns a double; cast to float (or keep as double) for SetOrigin.
        float yPos = (float)(firstPage.PageInfo.Height - topMargin);

        // Create a stamp that contains the header image.
        using (FileStream imgStream = File.OpenRead(bannerPath))
        {
            // Fully qualify the Stamp type to avoid ambiguity between Aspose.Pdf.Stamp and Aspose.Pdf.Facades.Stamp.
            Aspose.Pdf.Facades.Stamp imageStamp = new Aspose.Pdf.Facades.Stamp();
            imageStamp.BindImage(imgStream);          // bind the image from the stream
            imageStamp.SetOrigin(0, yPos);            // left‑edge, topMargin below the top edge

            // Apply the stamp to the PDF.
            using (PdfFileStamp pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPdf);
                pdfStamp.AddStamp(imageStamp);
                pdfStamp.Save(outputPdf);
            }
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
