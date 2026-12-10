// Extract ArtBox and CropBox from PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, retrieve the ArtBox and CropBox of page 13, and save the
// dimensions to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    // Simple DTO for JSON output
    public class Box
    {
        public double Llx { get; set; }
        public double Lly { get; set; }
        public double Urx { get; set; }
        public double Ury { get; set; }
    }

    public class PageBoxes
    {
        // Initialise non‑nullable properties to avoid CS8618 warnings
        public Box ArtBox { get; set; } = new Box();
        public Box CropBox { get; set; } = new Box();
    }

    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputJson = "page13_boxes.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF document using the high‑level Document API
            Document doc = new Document(inputPdf);

            // Ensure the document has at least 13 pages
            if (doc.Pages.Count < 13)
            {
                Console.Error.WriteLine("The PDF does not contain page 13.");
                return;
            }

            // Retrieve page 13 (1‑based index)
            Page page = doc.Pages[13];

            // Extract ArtBox dimensions (available directly on Page, not PageInfo)
            Rectangle artRect = page.ArtBox;
            Box artBox = new Box
            {
                Llx = artRect.LLX,
                Lly = artRect.LLY,
                Urx = artRect.URX,
                Ury = artRect.URY
            };

            // Extract CropBox dimensions (available directly on Page)
            Rectangle cropRect = page.CropBox;
            Box cropBox = new Box
            {
                Llx = cropRect.LLX,
                Lly = cropRect.LLY,
                Urx = cropRect.URX,
                Ury = cropRect.URY
            };

            // Prepare result object
            PageBoxes result = new PageBoxes
            {
                ArtBox = artBox,
                CropBox = cropBox
            };

            // Serialize to JSON with indentation for readability
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(result, options);

            // Write JSON to file
            File.WriteAllText(outputJson, json);
            Console.WriteLine($"Page 13 box dimensions saved to '{outputJson}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
