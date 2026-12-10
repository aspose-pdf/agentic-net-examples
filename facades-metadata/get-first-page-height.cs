// Get First Page Height from PDF
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, retrieve the height of the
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
        const string pdfPath = "input.pdf";
        const string outputPath = "PageHeight.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // PdfFileInfo implements IDisposable; use a using block for deterministic disposal
        using (PdfFileInfo info = new PdfFileInfo(pdfPath))
        {
            // Pages are 1‑based; retrieve the height of the first page
            double height = info.GetPageHeight(1);
            // Write the height value to a text file
            File.WriteAllText(outputPath, height.ToString());
        }

        Console.WriteLine($"First page height written to '{outputPath}'.");
    }
}