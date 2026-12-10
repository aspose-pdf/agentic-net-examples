// Retrieve PDF Page Height with PdfFileInfo
//
// Demonstrates how to load a PDF using Aspose.Pdf.Facades.PdfFileInfo, obtain the height of the
// first page, and write the value to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "HeightInfo.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block
        using (PdfFileInfo info = new PdfFileInfo())
        {
            // Bind the PDF file to the PdfFileInfo object
            info.BindPdf(inputPdf);

            // Get the height of the first page (pages are 1‑based)
            double pageHeight = info.GetPageHeight(1);

            // Write the height value to a text file
            File.WriteAllText(outputTxt, $"Page 1 Height: {pageHeight}");
        }

        Console.WriteLine($"Page height written to '{outputTxt}'.");
    }
}