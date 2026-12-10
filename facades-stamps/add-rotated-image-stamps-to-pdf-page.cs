// Add Rotated Image Stamps to a PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, adding two image stamps with different rotations on
// page 3, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";   // source PDF
        const string outputPdf  = "output.pdf";  // destination PDF
        const string imagePath1 = "stamp1.png";  // first stamp image
        const string imagePath2 = "stamp2.png";  // second stamp image

        // Verify files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imagePath1))
        {
            Console.Error.WriteLine($"Stamp image not found: {imagePath1}");
            return;
        }
        if (!File.Exists(imagePath2))
        {
            Console.Error.WriteLine($"Stamp image not found: {imagePath2}");
            return;
        }

        // Load the PDF document
        using (Document pdfDoc = new Document(inputPdf))
        {
            // PdfFileStamp implements IDisposable, so wrap it in a using block
            using (PdfFileStamp pdfStamp = new PdfFileStamp(pdfDoc))
            {
                // ----- First image stamp (30° rotation) -----
                Aspose.Pdf.Facades.Stamp stamp1 = new Aspose.Pdf.Facades.Stamp();
                stamp1.BindImage(imagePath1);          // bind the image file
                stamp1.Rotation = 30f;                // rotate 30 degrees
                stamp1.Pages = new[] { 3 };            // target page (1‑based index)
                // Optional positioning – here we place it at (100,500)
                stamp1.SetOrigin(100f, 500f);
                pdfStamp.AddStamp(stamp1);            // add the stamp

                // ----- Second image stamp (60° rotation) -----
                Aspose.Pdf.Facades.Stamp stamp2 = new Aspose.Pdf.Facades.Stamp();
                stamp2.BindImage(imagePath2);
                stamp2.Rotation = 60f;
                stamp2.Pages = new[] { 3 };
                // Optional positioning – offset from the first stamp
                stamp2.SetOrigin(300f, 500f);
                pdfStamp.AddStamp(stamp2);

                // Save the modified PDF
                pdfStamp.Save(outputPdf);
            }
        }

        Console.WriteLine($"Stamps added and saved to '{outputPdf}'.");
    }
}
