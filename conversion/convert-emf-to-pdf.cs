// Convert EMF Image to PDF
//
// Demonstrates loading an EMF file via the Image.File property, adding it to a PDF page, and saving
// the document as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string emfPath = "image.emf";
        const string outputPdf = "output.pdf";

        if (!File.Exists(emfPath))
        {
            Console.Error.WriteLine($"EMF file not found: {emfPath}");
            return;
        }

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document())
        {
            // Add a new page (pages are 1‑based)
            Page page = pdfDoc.Pages.Add();

            // Create an Image object and assign the EMF file path to its File property
            Image emfImage = new Image
            {
                File = emfPath
                // Optional: set Width/Height or other properties here
            };

            // Add the image to the page's content
            page.Paragraphs.Add(emfImage);

            // Save the document as PDF
            pdfDoc.Save(outputPdf);
        }

        Console.WriteLine($"EMF converted to PDF: {outputPdf}");
    }
}