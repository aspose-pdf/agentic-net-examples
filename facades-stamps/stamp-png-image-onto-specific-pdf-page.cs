// Stamp PNG Image onto Specific PDF Page
//
// Shows how to load a PDF with PdfFileStamp, bind a PNG image as a stamp, apply it to page 26, and
// save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string stampPng = "stamp.png";
        const string outputPdf = "output.pdf";
        const int pageIndex = 26; // page numbers are 1‑based

        // Verify that the source files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampPng))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampPng}");
            return;
        }

        // PdfFileStamp implements IDisposable, so wrap it in a using block
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            // Load the PDF document to be stamped
            pdfStamp.BindPdf(inputPdf);

            // Create a Facades Stamp and bind the PNG image
            Stamp imgStamp = new Stamp();
            imgStamp.BindImage(stampPng);

            // Position the stamp (lower‑left corner at (100,100))
            imgStamp.SetOrigin(100, 100);

            // Apply the stamp only to the desired page (1‑based index)
            imgStamp.Pages = new[] { pageIndex };

            // Place the stamp in front of existing content (false = foreground)
            imgStamp.IsBackground = false;

            // Add the configured stamp – AddStamp takes a single Stamp argument
            pdfStamp.AddStamp(imgStamp);

            // Save the modified PDF
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
