// Add Multiple Images to Specific PDF Pages Using PdfFileMend
//
// Shows how to bind an existing PDF, insert several images at defined coordinates on different
// pages, and save the modified document using Aspose.Pdf.Facades.PdfFileMend.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";

        // Define images, target page and rectangle coordinates (llx, lly, urx, ury)
        var images = new[]
        {
            new { Path = "image1.jpg", Page = 1, Llx = 100.0, Lly = 500.0, Urx = 300.0, Ury = 700.0 },
            new { Path = "image2.png", Page = 2, Llx = 50.0,  Lly = 400.0, Urx = 250.0, Ury = 600.0 },
            new { Path = "image3.tif", Page = 3, Llx = 150.0, Lly = 200.0, Urx = 350.0, Ury = 400.0 }
        };

        // Verify that the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        // Verify that all image files exist
        foreach (var img in images)
        {
            if (!File.Exists(img.Path))
            {
                Console.Error.WriteLine($"Image file not found: {img.Path}");
                return;
            }
        }

        // PdfFileMend does not implement IDisposable, so no using block is required
        PdfFileMend mend = new PdfFileMend();

        // Bind the source PDF to the mend object
        mend.BindPdf(inputPdf);

        // Add each image to its designated page and rectangle
        foreach (var img in images)
        {
            // AddImage(Stream imageStream, int pageNumber, float llx, float lly, float urx, float ury)
            using (FileStream imgStream = File.OpenRead(img.Path))
            {
                mend.AddImage(
                    imgStream,
                    img.Page,
                    (float)img.Llx,
                    (float)img.Lly,
                    (float)img.Urx,
                    (float)img.Ury);
            }
        }

        // Save the modified PDF
        mend.Save(outputPdf);

        Console.WriteLine($"Modified PDF saved to '{outputPdf}'.");
    }
}
