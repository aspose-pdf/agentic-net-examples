// Add Rotated JPEG Stamp to PDF Page
//
// Demonstrates using Aspose.Pdf.Facades.PdfFileStamp to bind a PDF, create an image stamp from a
// JPEG, set its size, rotate it 90 degrees, apply it to page 58, and save the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";   // source PDF
        const string jpgPath = "image.jpg";   // JPEG to stamp
        const string outputPath = "stamped_output.pdf";

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(jpgPath))
        {
            Console.Error.WriteLine($"Image not found: {jpgPath}");
            return;
        }

        try
        {
            // Bind the target PDF
            using (PdfFileStamp pdfFileStamp = new PdfFileStamp())
            {
                pdfFileStamp.BindPdf(pdfPath);

                // Create and configure the stamp (image stamp)
                Stamp stamp = new Stamp();
                stamp.BindImage(jpgPath);                     // bind the JPEG image
                stamp.SetImageSize(400F, 400F);                // size 400x400 points
                stamp.Rotation = 90;                          // rotate 90 degrees clockwise
                stamp.SetOrigin(0F, 0F);                      // position at lower‑left corner (optional)
                stamp.Pages = new int[] { 58 };               // apply only to page 58 (1‑based)
                stamp.IsBackground = false;                  // place on top of existing content

                // Apply the stamp to the PDF
                pdfFileStamp.AddStamp(stamp);

                // Save the resulting PDF
                pdfFileStamp.Save(outputPath);
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
