// Retrieve Dimensions of Specific PDF Pages
//
// Demonstrates how to open a PDF with Aspose.Pdf, access pages 3 and 5, read their width and
// height, and write the measurements to a text report.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string reportPath = "DimensionsReport.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Wrap Document in a using block for deterministic disposal (rule: document-disposal-with-using)
            using (Document doc = new Document(inputPdf))
            {
                // Ensure the PDF has at least five pages
                if (doc.Pages.Count < 5)
                {
                    Console.Error.WriteLine("The PDF does not contain five pages.");
                    return;
                }

                // Page indexing is 1‑based (rule: page-indexing-one-based)
                Page page3 = doc.Pages[3];
                Page page5 = doc.Pages[5];

                // Retrieve dimensions via PageInfo (Width and Height are in points)
                double width3 = page3.PageInfo.Width;
                double height3 = page3.PageInfo.Height;

                double width5 = page5.PageInfo.Width;
                double height5 = page5.PageInfo.Height;

                // Build the report content
                string report = $"Page 3 dimensions: Width = {width3} pt, Height = {height3} pt{Environment.NewLine}"
                              + $"Page 5 dimensions: Width = {width5} pt, Height = {height5} pt{Environment.NewLine}";

                // Write the report to a text file
                File.WriteAllText(reportPath, report);
                Console.WriteLine($"Dimensions written to {reportPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}