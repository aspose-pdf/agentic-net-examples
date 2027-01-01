// Extract First Page Dimensions from PDF
//
// Loads a PDF using Aspose.Pdf, reads the width and height of the first page, and writes those
// dimensions to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "PageDimensions.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF document using Aspose.Pdf.Document (PdfFileInfo does not expose page size information).
            Document pdfDoc = new Document(inputPdf);

            // Verify that the document contains at least one page.
            if (pdfDoc.Pages.Count == 0)
            {
                Console.Error.WriteLine("PDF contains no pages.");
                return;
            }

            // Retrieve the first page (1‑based index).
            Page firstPage = pdfDoc.Pages[1];

            // Width and Height are returned in points (1 point = 1/72 inch).
            double width = firstPage.PageInfo.Width;
            double height = firstPage.PageInfo.Height;

            // Prepare the dimension text.
            string dimensions = $"Width: {width}\r\nHeight: {height}";

            // Write dimensions to a text file.
            File.WriteAllText(outputTxt, dimensions);

            Console.WriteLine($"Page dimensions saved to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
