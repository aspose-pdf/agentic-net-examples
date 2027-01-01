// Retrieve PDF Page Dimensions with PdfFileInfo
//
// Demonstrates how to load a PDF using Aspose.Pdf.Facades.PdfFileInfo, obtain the width and height
// of the first page, and write the dimensions to a text report.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string reportPath = "DimensionsReport.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load PDF information using PdfFileInfo (implements IDisposable)
            using (PdfFileInfo info = new PdfFileInfo(inputPath))
            {
                // Page indexing is 1‑based
                double width = info.GetPageWidth(1);
                double height = info.GetPageHeight(1);

                // Prepare report content
                string report = $"Page 1 dimensions:{Environment.NewLine}" +
                                $"Width : {width} points{Environment.NewLine}" +
                                $"Height: {height} points{Environment.NewLine}";

                // Save report to a text file
                File.WriteAllText(reportPath, report);
                Console.WriteLine($"Dimensions saved to '{reportPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}