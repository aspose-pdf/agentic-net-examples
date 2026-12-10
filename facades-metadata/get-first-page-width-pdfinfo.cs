// Get First Page Width Using PdfFileInfo
//
// Demonstrates how to load a PDF with the PdfFileInfo facade, retrieve the width of the first page,
// and save the value to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "PageSize.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load PDF file information using the PdfFileInfo facade
            PdfFileInfo pdfInfo = new PdfFileInfo(inputPath);

            // Get the width of the first page (pages are 1‑based)
            double pageWidth = pdfInfo.GetPageWidth(1);

            // Write the width value to a text file
            File.WriteAllText(outputPath, pageWidth.ToString());

            Console.WriteLine($"First page width saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}