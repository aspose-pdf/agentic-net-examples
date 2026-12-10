// Compute MediaBox Area for Each PDF Page and Export to CSV
//
// Loads a PDF, iterates through its pages, calculates the area of each page's MediaBox, writes the
// results to a CSV file, and saves the (unchanged) PDF.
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
        const string csvPath       = "pages_media_box_areas.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load PDF and process pages
        using (Document doc = new Document(inputPdfPath))
        {
            // Prepare CSV writer
            using (StreamWriter csvWriter = new StreamWriter(csvPath, false))
            {
                csvWriter.WriteLine("PageNumber,MediaBoxArea");

                // Pages are 1‑based in Aspose.Pdf
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    // MediaBox is an Aspose.Pdf.Rectangle
                    Aspose.Pdf.Rectangle mediaBox = page.MediaBox;

                    double width  = mediaBox.URX - mediaBox.LLX;
                    double height = mediaBox.URY - mediaBox.LLY;
                    double area   = width * height;

                    csvWriter.WriteLine($"{i},{area}");
                }
            }

            // Save (unchanged) PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Processing complete. CSV saved to '{csvPath}'. PDF saved to '{outputPdfPath}'.");
    }
}