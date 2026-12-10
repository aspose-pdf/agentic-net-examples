// Generate PDF Page Size Report
//
// Loads a PDF, uses PdfFileInfo to obtain the page count, reads each page's width and height, and
// writes the dimensions to a text report.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string reportFile = "PageSizeReport.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF information using PdfFileInfo (facade API)
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf);
        int pageCount = pdfInfo.NumberOfPages; // total pages in the document

        // Load the full document to access page dimensions
        using (Document doc = new Document(inputPdf))
        using (StreamWriter writer = new StreamWriter(reportFile, false))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= pageCount; i++)
            {
                Page page = doc.Pages[i];
                double width = page.PageInfo.Width;   // width in points
                double height = page.PageInfo.Height; // height in points

                writer.WriteLine($"Page {i}: Width = {width} pt, Height = {height} pt");
            }
        }

        Console.WriteLine($"Page size report written to '{reportFile}'.");
    }
}