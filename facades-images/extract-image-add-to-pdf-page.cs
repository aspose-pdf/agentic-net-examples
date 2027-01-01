// Extract an Image and Insert It on a Specific PDF Page
//
// Demonstrates how to use Aspose.Pdf.Facades to extract the first image from a PDF and then add
// that image to page 35 at given coordinates, saving the result as a new PDF.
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
        const string tempImage = "extracted_image.jpg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // -----------------------------------------------------------------
        // Extract images from the source PDF using PdfExtractor
        // -----------------------------------------------------------------
        using (PdfExtractor extractor = new PdfExtractor())
        {
            extractor.BindPdf(inputPdf);
            extractor.ExtractImage();

            // Save the first image found to a temporary file
            if (!extractor.GetNextImage(tempImage))
            {
                Console.Error.WriteLine("No images were found in the source PDF.");
                return;
            }
        }

        // -----------------------------------------------------------------
        // Add the extracted image onto page 35 at coordinates (150,150)
        // -----------------------------------------------------------------
        using (PdfFileMend mend = new PdfFileMend())
        {
            mend.BindPdf(inputPdf);

            // Define rectangle for the image (200x200 size)
            float llx = 150f;
            float lly = 150f;
            float urx = 350f; // 150 + 200
            float ury = 350f; // 150 + 200

            // AddImage(imagePath, pageNumber, llx, lly, urx, ury)
            mend.AddImage(tempImage, 35, llx, lly, urx, ury);

            mend.Save(outputPdf);
        }

        // Clean up the temporary image file
        try { File.Delete(tempImage); } catch { }

        Console.WriteLine($"Modified PDF saved to '{outputPdf}'.");
    }
}
