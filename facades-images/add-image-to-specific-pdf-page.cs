// Add Image to Specific PDF Page Using PdfFileMend
//
// Demonstrates how to bind an existing PDF with PdfFileMend, insert an image into a defined
// rectangle on page 26, and save the modified document.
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
        const string inputPdf = "input.pdf";
        const string imageFile = "image.jpg";
        const string outputPdf = "output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imageFile))
        {
            Console.Error.WriteLine($"Image file not found: {imageFile}");
            return;
        }

        // PdfFileMend does NOT implement IDisposable, so no using block
        PdfFileMend mend = new PdfFileMend();

        // Bind the source PDF document
        mend.BindPdf(inputPdf);

        // Define the rectangle coordinates where the image will be placed
        // (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
        float llx = 50f;
        float lly = 50f;
        float urx = 250f;
        float ury = 250f;

        // Add the image to page 26 – use the overload that takes an int[] of page numbers
        mend.AddImage(imageFile, new int[] { 26 }, llx, lly, urx, ury);

        // Save the modified PDF
        mend.Save(outputPdf);

        Console.WriteLine($"Image added to page 26 and saved as '{outputPdf}'.");
    }
}
