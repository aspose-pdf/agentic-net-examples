// Retrieve PDF Page Width with PdfFileInfo
//
// Demonstrates how to load a PDF using Aspose.Pdf.Facades.PdfFileInfo, obtain the width of a
// specific page, and save the result to a text file.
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
        const string outputTxt = "WidthInfo.txt";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable, so wrap it in a using block
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
            {
                // Pages are 1‑based; retrieve the width of the first page
                double pageWidth = pdfInfo.GetPageWidth(1);

                // Save the width information to a text file
                File.WriteAllText(outputTxt, $"Page 1 width: {pageWidth}");
            }

            Console.WriteLine($"Width information saved to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}