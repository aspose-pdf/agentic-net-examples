// Add Image and Formatted Text Overlay to Specific PDF Page
//
// Shows how to bind an existing PDF with PdfFileMend, place an image on page 33 at (250,250),
// overlay formatted text at the same location, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string imagePath = "image.png";

        // Verify required files exist.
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

        // PdfFileMend does not implement IDisposable, so no using block is needed.
        PdfFileMend mend = new PdfFileMend();

        // Bind the existing PDF document.
        mend.BindPdf(inputPdf);

        // Add the image to page 33 at coordinates (250, 250).
        // The overload expects a rectangle (llx, lly, urx, ury). We'll place a 100x100 image.
        mend.AddImage(imagePath, 33, 250f, 250f, 350f, 350f);

        // Prepare formatted text.
        // Fully qualify System.Drawing.Color and Aspose.Pdf.Facades.FontStyle to avoid ambiguity.
        FormattedText ft = new FormattedText(
            "Overlay",
            System.Drawing.Color.Blue,
            Aspose.Pdf.Facades.FontStyle.Helvetica,
            EncodingType.Winansi,
            false,
            24f);

        // Add the formatted text to the same page and position.
        // Overload: AddText(FormattedText, int pageNumber, float llx, float lly)
        mend.AddText(ft, 33, 250f, 250f);

        // Save the modified PDF to the output file.
        mend.Save(outputPdf);
        mend.Close();

        Console.WriteLine($"Modified PDF saved to '{outputPdf}'.");
    }
}
