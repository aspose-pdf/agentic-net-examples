// Extract Image Heights from PDF to CSV
//
// Loads a PDF, iterates through each page's image resources, retrieves the height of each XImage,
// and writes the page number, image index, and height to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "image_heights.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Prepare a StreamWriter for the CSV output
                using (StreamWriter csvWriter = new StreamWriter(outputCsvPath, false))
                {
                    // Write CSV header
                    csvWriter.WriteLine("PageNumber,ImageIndex,Height");

                    // Iterate over all pages (1‑based indexing)
                    for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
                    {
                        Page page = pdfDoc.Pages[pageNum];
                        int imageIdx = 0;

                        // Enumerate images using the correct foreach pattern
                        foreach (XImage img in page.Resources.Images)
                        {
                            imageIdx++;
                            // Height is a double; format as invariant string for CSV
                            string heightStr = img.Height.ToString(System.Globalization.CultureInfo.InvariantCulture);
                            csvWriter.WriteLine($"{pageNum},{imageIdx},{heightStr}");
                        }
                    }
                }
            }

            Console.WriteLine($"Image heights have been written to '{outputCsvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}