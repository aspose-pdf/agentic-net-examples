// Convert EMF to PDF using ImageStream
//
// Demonstrates loading an EMF image via a FileStream, embedding it into an Aspose.Pdf page using
// the Image.ImageStream property, and saving the result as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string emfPath = "image.emf";
        const string pdfPath = "output.pdf";

        if (!File.Exists(emfPath))
        {
            Console.Error.WriteLine($"EMF file not found: {emfPath}");
            return;
        }

        // Load the EMF image via a stream and embed it into a PDF page
        using (FileStream emfStream = File.OpenRead(emfPath))
        using (Document pdfDoc = new Document())
        {
            // Add a new page to the document
            Page page = pdfDoc.Pages.Add();

            // Create an Image object and assign the EMF stream
            Image img = new Image
            {
                ImageStream = emfStream
                // Optional: set Width/Height or Scale to control size
                // Width = 500,
                // Height = 400
            };

            // Add the image to the page's content
            page.Paragraphs.Add(img);

            // Save the resulting PDF
            pdfDoc.Save(pdfPath);
        }

        Console.WriteLine($"EMF successfully converted to PDF: {pdfPath}");
    }
}