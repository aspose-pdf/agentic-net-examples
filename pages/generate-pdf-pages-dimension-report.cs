// Generate PDF Pages Dimension Report
//
// Loads a PDF, iterates through each page to obtain its width and height, and writes a summary
// report to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportPath   = "PagesReport.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Prepare a list of report lines
            var reportLines = new System.Collections.Generic.List<string>
            {
                $"Document: {Path.GetFileName(inputPdfPath)}",
                $"Total pages: {doc.Pages.Count}",
                ""
            };

            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                // Page dimensions are available via PageInfo
                double width  = page.PageInfo.Width;
                double height = page.PageInfo.Height;

                reportLines.Add($"Page {i}: Width = {width:F2} pt, Height = {height:F2} pt");
            }

            // Write the summary report to a text file
            File.WriteAllLines(reportPath, reportLines);
            Console.WriteLine($"Pages report generated: {reportPath}");
        }
    }
}