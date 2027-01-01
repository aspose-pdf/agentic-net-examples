// Get PDF Page Height Using PdfFileInfo
//
// Shows how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, retrieve the height of a specific
// page, and write the result to a text file.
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
        const string outputTxt = "HeightInfo.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
        {
            // Page numbers are 1‑based. Retrieve the height of the first page.
            double pageHeight = pdfInfo.GetPageHeight(1);

            // Write the height value to a text file.
            File.WriteAllText(outputTxt, $"Page 1 Height: {pageHeight}");
        }

        Console.WriteLine($"Page height written to '{outputTxt}'.");
    }
}