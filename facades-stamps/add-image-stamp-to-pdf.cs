// Add Image Stamp to PDF with Background
//
// Shows how to load a PDF, apply an image stamp at a specific origin with compression quality and
// background placement, and save the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "catalog.pdf";
        const string outputPdf = "catalog_combined.pdf";
        const string stampImage = "stamp.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        try
        {
            using (PdfFileStamp pdfStamp = new PdfFileStamp())
            {
                // Load the source PDF
                pdfStamp.BindPdf(inputPdf);

                // Configure the image stamp using the Facades Stamp class
                Stamp imgStamp = new Stamp();
                imgStamp.BindImage(stampImage);
                imgStamp.SetOrigin(300, 400);   // X and Y coordinates of the origin
                imgStamp.Quality = 70;          // Compression quality (0‑100)
                imgStamp.IsBackground = true;  // Place stamp behind existing content

                // Apply the stamp to the document (all pages by default)
                pdfStamp.AddStamp(imgStamp);

                // Save the stamped PDF
                pdfStamp.Save(outputPdf);
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
