// Extract PDF Page Dimensions
//
// Loads a PDF file, reads the MediaBox of each page to calculate width and height in points, and
// writes a summary of the dimensions to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string summaryPath = "pages_summary.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(pdfPath))
            using (StreamWriter writer = new StreamWriter(summaryPath, false))
            {
                // Pages are 1‑based in Aspose.Pdf
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];
                    // MediaBox defines the page size (in points, 1/72 inch)
                    Aspose.Pdf.Rectangle mediaBox = page.MediaBox;
                    double width = mediaBox.URX - mediaBox.LLX;
                    double height = mediaBox.URY - mediaBox.LLY;

                    writer.WriteLine($"Page {i}: Width = {width:F2} pt, Height = {height:F2} pt");
                }
            }

            Console.WriteLine($"Page dimensions written to '{summaryPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}