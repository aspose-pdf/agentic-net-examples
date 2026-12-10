// Add Image Stamp to Specific PDF Page
//
// Demonstrates loading a PDF, binding a JPEG image as a stamp, setting it to appear in front of
// content on page 46, and saving the result.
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
        const string imagePath = "stamp.jpg";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        try
        {
            // Create and configure the stamp (the object that holds image, position, pages, etc.)
            Stamp stamp = new Stamp();
            stamp.BindImage(imagePath);          // bind the JPEG image to the stamp
            stamp.IsBackground = false;          // place stamp in front of page content
            stamp.Pages = new[] { 46 };           // apply only to page 46 (1‑based index)

            // Apply the stamp to the target PDF
            using (PdfFileStamp pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPdf);      // load source PDF
                pdfStamp.AddStamp(stamp);        // add the prepared stamp
                pdfStamp.Save(outputPdf);        // save the result
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
