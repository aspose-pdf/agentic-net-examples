// Get PDF Page Width Using PdfFileInfo
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, retrieve the width of a
// specific page, and save the value to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "WidthInfo.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
        {
            // Page numbers are 1‑based. Get the width of the first page.
            double pageWidth = pdfInfo.GetPageWidth(1);

            // Write the width value to a text file.
            File.WriteAllText(outputTxt, $"Page 1 width: {pageWidth}");
        }

        Console.WriteLine($"Page width saved to '{outputTxt}'.");
    }
}