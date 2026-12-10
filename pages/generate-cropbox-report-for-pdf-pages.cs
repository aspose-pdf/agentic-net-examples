// Generate CropBox Report for PDF Pages
//
// Loads a PDF, iterates through each page, records the page number and its CropBox coordinates into
// a text report, and saves the (unchanged) PDF to a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string reportPath    = "pages_report.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Create (or overwrite) the text report
            using (StreamWriter writer = new StreamWriter(reportPath, false))
            {
                // Pages are 1‑based in Aspose.Pdf
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    // CropBox is an Aspose.Pdf.Rectangle
                    Aspose.Pdf.Rectangle cropBox = page.CropBox;

                    // Record page number and CropBox coordinates
                    writer.WriteLine(
                        $"Page {i}: CropBox = [{cropBox.LLX}, {cropBox.LLY}, {cropBox.URX}, {cropBox.URY}]");
                }
            }

            // Save the (unchanged) PDF to a new file
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Report written to '{reportPath}'. PDF saved to '{outputPdfPath}'.");
    }
}