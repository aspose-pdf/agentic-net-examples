// Add PNG Image to a Specific PDF Page with PdfFileMend
//
// Demonstrates how to bind an existing PDF using PdfFileMend, insert a PNG image onto page 18 at
// coordinates (300,300), and save the modified document.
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
        const string imagePng = "image.png";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imagePng))
        {
            Console.Error.WriteLine($"Image file not found: {imagePng}");
            return;
        }

        // Create PdfFileMend instance.
        PdfFileMend mend = new PdfFileMend();

        // Bind the PDF using a Document object.
        using (Document doc = new Document(inputPdf))
        {
            mend.BindPdf(doc);

            // Add the PNG image to page 18 at coordinates (300,300).
            // The overload expects an int[] of page numbers and the image rectangle (left, bottom, width, height).
            // Width and height are set to the image's original size; here we use 300x300 as an example.
            mend.AddImage(imagePng, new int[] { 18 }, 300f, 300f, 300f, 300f);
        }

        // Save the updated PDF.
        mend.Save(outputPdf);

        Console.WriteLine($"Image added and saved to '{outputPdf}'.");
    }
}
