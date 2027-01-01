// Get First Page Width from PDF using PdfFileInfo
//
// Shows how to load a PDF with PdfFileInfo, retrieve the width of the first page, and write the
// value to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;   // PdfFileInfo resides here

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "PageSize.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
        {
            // Page indices are 1‑based; get the width of the first page
            double pageWidth = pdfInfo.GetPageWidth(1);

            // Write the width to a text file
            File.WriteAllText(outputTxt, $"First page width: {pageWidth}");
        }

        Console.WriteLine($"Page width saved to '{outputTxt}'.");
    }
}