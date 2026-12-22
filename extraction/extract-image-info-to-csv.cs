// Extract Image Metadata from PDF Page 26 to CSV
//
// The example loads a PDF, accesses page 26, iterates over all images on that page, extracts each
// image's name and resolution, and writes the information to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "images_page26.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 26 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 26)
            {
                Console.Error.WriteLine("The document contains fewer than 26 pages.");
                return;
            }

            // Get page 26
            Page page = doc.Pages[26];

            // Prepare CSV content
            var csvBuilder = new StringBuilder();
            csvBuilder.AppendLine("FileName,Resolution,Rectangle");

            // Iterate over all images used on this page
            foreach (XImage img in page.Resources.Images)
            {
                // FileName – the resource name (may be empty if the image was added from a stream)
                string fileName = img.Name ?? string.Empty;

                // Resolution – width x height (in points)
                string resolution = $"{img.Width}x{img.Height}";

                // Rectangle – core API does not expose the placement rectangle directly.
                // As a placeholder we write "N/A". If placement data is required,
                // a Facades absorber would be needed, which is outside the core API scope.
                string rectangle = "N/A";

                csvBuilder.AppendLine($"{EscapeCsv(fileName)},{resolution},{rectangle}");
            }

            // Write CSV to disk
            File.WriteAllText(outputCsvPath, csvBuilder.ToString());
            Console.WriteLine($"CSV file created: {outputCsvPath}");
        }
    }

    // Helper to escape CSV fields that may contain commas or quotes
    static string EscapeCsv(string field)
    {
        if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
        {
            field = field.Replace("\"", "\"\"");
            return $"\"{field}\"";
        }
        return field;
    }
}