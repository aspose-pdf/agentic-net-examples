// Retrieve PDF Page Dimensions Using PdfFileInfo
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, obtain the width and height
// of the first page, and write the dimensions to a text report.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportPath   = "DimensionsReport.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block
        using (PdfFileInfo info = new PdfFileInfo())
        {
            // Bind the PDF file to the PdfFileInfo instance
            info.BindPdf(inputPdfPath);

            // Retrieve dimensions of the first page (pages are 1‑based)
            double width  = info.GetPageWidth(1);
            double height = info.GetPageHeight(1);

            // Prepare report content
            string report = $"Page 1 Dimensions:{Environment.NewLine}" +
                            $"Width : {width} points{Environment.NewLine}" +
                            $"Height: {height} points{Environment.NewLine}";

            // Write the report to a text file
            File.WriteAllText(reportPath, report);
        }

        Console.WriteLine($"Dimensions report saved to '{reportPath}'.");
    }
}