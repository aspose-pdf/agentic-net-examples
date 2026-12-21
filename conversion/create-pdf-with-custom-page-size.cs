// Create PDF with Custom Page Size
//
// Demonstrates how to set custom width and height for a PDF page using Aspose.Pdf's PageInfo and
// add a text fragment to the page.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Create a new PDF document.
        using (Document pdfDoc = new Document())
        {
            // Add a page with custom dimensions (A4 size in points).
            Page page = pdfDoc.Pages.Add();
            page.PageInfo.Width = 595;   // A4 width in points (8.27 inches * 72)
            page.PageInfo.Height = 842;  // A4 height in points (11.69 inches * 72)

            // Add a sample text fragment to demonstrate the page works.
            TextFragment text = new TextFragment("Custom page size example")
            {
                // Position the text near the top-left corner.
                Position = new Position(50, page.PageInfo.Height - 42) // 42 points down from top
            };
            page.Paragraphs.Add(text);

            // Save the resulting PDF.
            pdfDoc.Save("custom_page.pdf");
        }

        Console.WriteLine("PDF with custom dimensions saved as 'custom_page.pdf'.");
    }
}
