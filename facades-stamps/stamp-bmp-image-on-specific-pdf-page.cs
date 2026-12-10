// Stamp BMP Image on Specific PDF Page
//
// Shows how to load a PDF, bind a BMP image as a stamp, position it on page 28, and save the
// modified document using Aspose.Pdf.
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
        const string inputPdfPath = "input.pdf";
        const string bmpImagePath = "stamp.bmp";
        const string outputPdfPath = "output.pdf";
        const int targetPage = 28;

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(bmpImagePath))
        {
            Console.Error.WriteLine($"BMP image not found: {bmpImagePath}");
            return;
        }

        try
        {
            // Load the document only to obtain page dimensions (optional, but useful for positioning)
            using (Document doc = new Document(inputPdfPath))
            {
                // Create a Facade Stamp that will hold the image
                Aspose.Pdf.Facades.Stamp imageStamp = new Aspose.Pdf.Facades.Stamp();
                imageStamp.BindImage(bmpImagePath);

                // Apply the stamp only to the required page
                imageStamp.Pages = new[] { targetPage };

                // OPTIONAL: position the stamp. Here we place it 20 points below the top edge.
                // SetOrigin expects float values, so cast the double values accordingly.
                var page = doc.Pages[targetPage];
                imageStamp.SetOrigin(0f, (float)(page.PageInfo.Height - 20));

                // Stamp the PDF
                using (PdfFileStamp pdfFileStamp = new PdfFileStamp())
                {
                    pdfFileStamp.BindPdf(inputPdfPath);
                    pdfFileStamp.AddStamp(imageStamp);
                    pdfFileStamp.Save(outputPdfPath);
                }
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
