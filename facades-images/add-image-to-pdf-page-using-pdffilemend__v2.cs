// Add Image to Specific PDF Page Preserving Aspect Ratio
//
// Shows how to load a PDF, compute an image's height to maintain its original aspect ratio, and
// insert the image onto page six using Aspose.Pdf.Facades.PdfFileMend.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputPdf = "output.pdf";
        const string imagePath = "image.jpg";

        // Target page (1‑based indexing)
        const int targetPage = 6;

        // Position where the image will be placed (lower‑left corner)
        const double x = 100; // points from the left
        const double y = 100; // points from the bottom

        // Desired width; height will be calculated to keep the original aspect ratio
        const double width = 200;

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Determine height that preserves the image's aspect ratio
        double height;
        // Fully qualify System.Drawing.Image to avoid ambiguity with Aspose.Pdf.Image
        using (System.Drawing.Image img = System.Drawing.Image.FromFile(imagePath))
        {
            double aspect = (double)img.Height / img.Width; // height / width
            height = width * aspect;
        }

        // PdfFileMend works with a bound Document instance.
        PdfFileMend mend = new PdfFileMend();
        using (Document doc = new Document(inputPdf))
        {
            // Bind the source PDF to the PdfFileMend instance.
            mend.BindPdf(doc);

            // Add the image to the specified page. The overload expects an int[] of page numbers.
            // Coordinates and dimensions are passed as floats (points).
            mend.AddImage(
                imagePath,
                new int[] { targetPage },
                (float)x,
                (float)y,
                (float)width,
                (float)height);

            // Save the modified PDF.
            mend.Save(outputPdf);
        }

        Console.WriteLine($"Image added to page {targetPage} (preserving aspect ratio) and saved as '{outputPdf}'.");
    }
}
