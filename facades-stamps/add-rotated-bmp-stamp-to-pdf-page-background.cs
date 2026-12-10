// Add Rotated BMP Stamp as Background to PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, binding a BMP image as a stamp, rotating it 270°,
// setting it as a background on page 53, and saving the resulting PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string bmpImage   = "stamp.bmp";
        const string outputPdf  = "output.pdf";
        const int    pageNumber = 53;
        const int    rotation   = 270; // degrees

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(bmpImage))
        {
            Console.Error.WriteLine($"BMP image not found: {bmpImage}");
            return;
        }

        try
        {
            // Load the source PDF and apply a bitmap stamp on page 53
            using (PdfFileStamp fileStamp = new PdfFileStamp())
            {
                // Bind the target PDF that will receive the stamp
                fileStamp.BindPdf(inputPdf);

                // Configure the stamp (image, rotation, background, target pages)
                Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
                stamp.BindImage(bmpImage);          // use the BMP as stamp content
                stamp.Rotation = rotation;          // rotate 270°
                stamp.IsBackground = true;          // place behind existing content
                stamp.Pages = new[] { pageNumber }; // apply only to page 53

                // Add the prepared stamp to the PdfFileStamp instance
                fileStamp.AddStamp(stamp);

                // Save the resulting PDF
                fileStamp.Save(outputPdf);
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
