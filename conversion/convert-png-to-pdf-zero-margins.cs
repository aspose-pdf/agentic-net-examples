// Convert PNG Image to PDF with Zero Margins
//
// Demonstrates loading a PNG image from a stream, creating a PDF document with zero page margins,
// and embedding the image to fill the entire page using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputImagePath = "image.png";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(inputImagePath))
        {
            Console.Error.WriteLine($"Image file not found: {inputImagePath}");
            return;
        }

        // Load PNG image from a stream and create a PDF with zero margins
        using (FileStream imgStream = File.OpenRead(inputImagePath))
        using (Document pdfDoc = new Document())
        {
            // Add a new page to the document
            Page page = pdfDoc.Pages.Add();

            // Set all page margins to zero (MarginInfo is the correct type)
            page.PageInfo.Margin = new MarginInfo(0, 0, 0, 0);

            // Create an Image paragraph that reads the PNG from the stream
            Image pdfImage = new Image
            {
                ImageStream = imgStream,
                // Stretch the image to fill the whole page area
                FixWidth = page.PageInfo.Width,
                FixHeight = page.PageInfo.Height
            };

            // Add the image to the page content
            page.Paragraphs.Add(pdfImage);

            // Save the resulting PDF
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PNG successfully converted to PDF: {outputPdfPath}");
    }
}
