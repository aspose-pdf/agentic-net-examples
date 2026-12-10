// Extract First Page Dimensions from PDF
//
// Loads a PDF file using Aspose.Pdf, reads the width and height of the first page, and writes these
// dimensions to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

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
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF with the high‑level Document API (PdfFileInfo does not expose PageInfo)
            Document pdfDoc = new Document(inputPdf);

            if (pdfDoc.Pages.Count < 1)
            {
                Console.Error.WriteLine("PDF contains no pages.");
                return;
            }

            // Pages are 1‑based in Aspose.Pdf
            var firstPage = pdfDoc.Pages[1];
            double width = firstPage.PageInfo.Width;
            double height = firstPage.PageInfo.Height;

            string content = $"Width: {width}{Environment.NewLine}Height: {height}";
            File.WriteAllText(outputTxt, content);
            Console.WriteLine($"Page dimensions saved to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
