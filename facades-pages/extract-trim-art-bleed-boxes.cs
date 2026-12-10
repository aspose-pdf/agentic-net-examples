// Extract Trim, Art, and Bleed Boxes from PDF Pages
//
// Shows how to load a PDF with Aspose.Pdf, read the TrimBox of page 2, ArtBox of page 3, and
// BleedBox of page 4, and write the rectangle data to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using System.Text.Json;

public class RectangleDto
{
    public double Llx { get; set; }
    public double Lly { get; set; }
    public double Urx { get; set; }
    public double Ury { get; set; }
}

public class PageBoxes
{
    public RectangleDto? TrimBox { get; set; }
    public RectangleDto? ArtBox { get; set; }
    public RectangleDto? BleedBox { get; set; }
}

class Program
{
    static RectangleDto? ConvertRect(Aspose.Pdf.Rectangle? rect)
    {
        if (rect == null) return null;
        return new RectangleDto
        {
            Llx = rect.LLX,
            Lly = rect.LLY,
            Urx = rect.URX,
            Ury = rect.URY
        };
    }

    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputJson = "page_boxes.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load PDF using the core Document API – PdfPageEditor does not expose page‑box information.
            var doc = new Document(inputPdf);

            // Pages collection is 1‑based.
            var page2 = doc.Pages.Count >= 2 ? doc.Pages[2] : null;
            var page3 = doc.Pages.Count >= 3 ? doc.Pages[3] : null;
            var page4 = doc.Pages.Count >= 4 ? doc.Pages[4] : null;

            var result = new PageBoxes
            {
                TrimBox = ConvertRect(page2?.TrimBox),
                ArtBox = ConvertRect(page3?.ArtBox),
                BleedBox = ConvertRect(page4?.BleedBox)
            };

            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(result, jsonOptions);
            File.WriteAllText(outputJson, json);
            Console.WriteLine($"Box information saved to '{outputJson}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
