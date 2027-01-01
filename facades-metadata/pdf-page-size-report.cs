// Generate PDF Page Size Report Using PdfFileInfo
//
// Loads a PDF with PdfFileInfo, reads each page's width and height via PageInfo, and writes the
// dimensions to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string reportPath = "PageSizeReport.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF information using PdfFileInfo (facades API)
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPath);
        int pageCount = pdfInfo.NumberOfPages; // total pages in the document

        // Load the document to obtain page dimensions (PageInfo)
        using (Document doc = new Document(inputPath))
        {
            using (StreamWriter writer = new StreamWriter(reportPath, false))
            {
                writer.WriteLine($"Total Pages: {pageCount}");
                writer.WriteLine();

                // Iterate pages (1‑based indexing)
                for (int i = 1; i <= pageCount; i++)
                {
                    // PageInfo provides Width and Height in points
                    PageInfo pageInfo = doc.Pages[i].PageInfo;
                    double width  = pageInfo.Width;
                    double height = pageInfo.Height;

                    writer.WriteLine($"Page {i}: Width = {width} pt, Height = {height} pt");
                }
            }
        }

        Console.WriteLine($"Page size report written to '{reportPath}'.");
    }
}