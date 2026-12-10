// Add Image Stamp to Specific PDF Pages
//
// Demonstrates loading a PDF with PdfFileStamp, adding an image stamp to pages 2 and 8 with a
// 60-degree rotation, and saving the modified document.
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
        const string inputPdf   = "presentation.pdf";
        const string outputPdf  = "presentation_multi.pdf";
        const string stampImage = "stamp.png"; // image to use as stamp

        // Verify required files exist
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
            // PdfFileStamp implements IDisposable – wrap in using for deterministic disposal
            using (PdfFileStamp pdfStamp = new PdfFileStamp())
            {
                // Bind the source PDF document
                pdfStamp.BindPdf(inputPdf);

                // Create a Stamp, bind the image, set rotation and target pages
                Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
                stamp.BindImage(stampImage);
                stamp.Rotation = 60f;                     // rotate the stamp 60 degrees
                stamp.Pages = new int[] { 2, 8 };         // pages that will receive the stamp
                stamp.IsBackground = false;               // place stamp in front of existing content (optional)

                // Add the configured stamp to the PDF
                pdfStamp.AddStamp(stamp);

                // Save the modified PDF to the target file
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
