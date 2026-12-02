using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string imagePngPath = "stamp.png";
        const string outputPdfPath = "output.pdf";
        const int targetPage = 54;
        const int rotationDeg = 360; // full rotation, effectively no change

        // Verify files exist before proceeding
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(imagePngPath))
        {
            Console.Error.WriteLine($"Image not found: {imagePngPath}");
            return;
        }

        try
        {
            // ------------------------------------------------------------
            // 1. Configure the stamp (image, rotation, background, pages)
            // ------------------------------------------------------------
            var stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindImage(imagePngPath);          // bind the PNG image
            stamp.Rotation = rotationDeg;           // rotate the stamp (360° = no visual change)
            stamp.IsBackground = false;            // draw over page content
            stamp.Pages = new[] { targetPage };     // apply only to page 54

            // ------------------------------------------------------------
            // 2. Apply the stamp to the PDF using PdfFileStamp
            // ------------------------------------------------------------
            using (var pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPdfPath);    // source PDF
                pdfStamp.AddStamp(stamp);           // add the prepared stamp
                pdfStamp.Save(outputPdfPath);       // write output
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during stamping: {ex.Message}");
        }
    }
}
