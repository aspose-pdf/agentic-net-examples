// Add Image to Specific PDF Page Using PdfFileMend
//
// Shows how to bind an existing PDF, insert an image into a rectangle on page 27, and save the
// updated file using the PdfFileMend facade.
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

        // PdfFileMend does not implement IDisposable, so no using block
        PdfFileMend mend = new PdfFileMend();

        // Load the existing PDF
        mend.BindPdf(inputPdf);

        // Add the image to page 27 within the defined rectangle (100,100)-(400,400)
        // Use the overload that accepts an int[] of page numbers and individual float coordinates.
        mend.AddImage(imageFile, new int[] { 27 }, 100f, 100f, 400f, 400f);

        // Save the updated PDF
        mend.Save(outputPdf);

        Console.WriteLine($"Image added and saved to '{outputPdf}'.");
    }
}
