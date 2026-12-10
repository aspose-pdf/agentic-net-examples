// Export PDF BleedBox Values to CSV
//
// Loads a PDF using Aspose.Pdf, reads the BleedBox rectangle for each page, and writes the
// coordinates to a CSV report.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input PDF path
        const string inputPdf = "input.pdf";
        // Output CSV report path
        const string outputCsv = "BleedBoxReport.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPdf}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Prepare the CSV file (overwrites if it already exists)
            using (StreamWriter writer = new StreamWriter(outputCsv, false))
            {
                // Write CSV header
                writer.WriteLine("PageNumber,LLX,LLY,URX,URY");

                // Pages are 1‑based in Aspose.Pdf
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    // Retrieve the page
                    Page page = doc.Pages[i];

                    // BleedBox is an Aspose.Pdf.Rectangle; it may be null if not defined
                    Aspose.Pdf.Rectangle bleedBox = page.BleedBox;

                    // If BleedBox is not set, write empty values
                    if (bleedBox != null)
                    {
                        writer.WriteLine($"{i},{bleedBox.LLX},{bleedBox.LLY},{bleedBox.URX},{bleedBox.URY}");
                    }
                    else
                    {
                        writer.WriteLine($"{i},,,,");

                    }
                }
            }
        }

        Console.WriteLine($"BleedBox report generated: {outputCsv}");
    }
}