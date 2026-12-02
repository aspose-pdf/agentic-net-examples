using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "flyer.pdf";
        const string outputPdf = "flyer_rotated.pdf";
        const string imagePath = "stamp_image.png"; // path to the image to use as stamp

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {imagePath}");
            return;
        }

        try
        {
            // Bind the source PDF to the PdfFileStamp facade
            using (var fileStamp = new PdfFileStamp())
            {
                fileStamp.BindPdf(inputPdf);

                // Create a Facades stamp, bind the image and configure it
                var stamp = new Aspose.Pdf.Facades.Stamp();
                stamp.BindImage(imagePath);
                stamp.Rotation = 270;               // rotate 270 degrees
                stamp.Pages = new[] { 3 };          // apply only to page 3

                // Add the configured stamp to the document
                fileStamp.AddStamp(stamp);

                // Save the modified PDF
                fileStamp.Save(outputPdf);
            }

            Console.WriteLine($"Rotated image stamp added to page 3 and saved as '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
