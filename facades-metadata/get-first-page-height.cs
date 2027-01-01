// Get First Page Height from PDF using PdfFileInfo
//
// Demonstrates loading a PDF with PdfFileInfo, retrieving the height of the first page, and writing
// the value to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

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

        // PdfFileInfo implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo info = new PdfFileInfo(pdfPath))
        {
            // GetPageHeight expects a 1‑based page index.
            double height = info.GetPageHeight(1);

            // Write the height value to a text file.
            File.WriteAllText(outputPath, height.ToString());

            Console.WriteLine($"First page height ({height}) written to '{outputPath}'.");
        }
    }
}