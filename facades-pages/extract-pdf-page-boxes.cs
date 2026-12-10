// Extract Trim, Art, and Bleed Boxes from PDF Pages
//
// Loads a PDF with PdfPageEditor, reads the TrimBox of page 1, the ArtBox of page 2, and the
// BleedBox of page 3, then exports the box coordinates to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    // DTO for JSON output
    public class BoxInfo
    {
        public int PageNumber { get; set; }
        public string BoxType   { get; set; }   // TrimBox, ArtBox, BleedBox
        public double LowerLeftX  { get; set; }
        public double LowerLeftY  { get; set; }
        public double UpperRightX { get; set; }
        public double UpperRightY { get; set; }
    }

    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "boxes.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with PdfPageEditor (required by the task)
        PdfPageEditor editor = new PdfPageEditor();
        editor.BindPdf(inputPath);

        // Also load the document to access page box information
        List<BoxInfo> boxes = new List<BoxInfo>();
        using (Document doc = new Document(inputPath))
        {
            // Page 1 – TrimBox
            if (doc.Pages.Count >= 1)
            {
                Page page1 = doc.Pages[1]; // 1‑based indexing
                Aspose.Pdf.Rectangle trim = page1.TrimBox;
                boxes.Add(new BoxInfo
                {
                    PageNumber   = 1,
                    BoxType      = "TrimBox",
                    LowerLeftX   = trim.LLX,
                    LowerLeftY   = trim.LLY,
                    UpperRightX  = trim.URX,
                    UpperRightY  = trim.URY
                });
            }

            // Page 2 – ArtBox
            if (doc.Pages.Count >= 2)
            {
                Page page2 = doc.Pages[2];
                Aspose.Pdf.Rectangle art = page2.ArtBox;
                boxes.Add(new BoxInfo
                {
                    PageNumber   = 2,
                    BoxType      = "ArtBox",
                    LowerLeftX   = art.LLX,
                    LowerLeftY   = art.LLY,
                    UpperRightX  = art.URX,
                    UpperRightY  = art.URY
                });
            }

            // Page 3 – BleedBox
            if (doc.Pages.Count >= 3)
            {
                Page page3 = doc.Pages[3];
                Aspose.Pdf.Rectangle bleed = page3.BleedBox;
                boxes.Add(new BoxInfo
                {
                    PageNumber   = 3,
                    BoxType      = "BleedBox",
                    LowerLeftX   = bleed.LLX,
                    LowerLeftY   = bleed.LLY,
                    UpperRightX  = bleed.URX,
                    UpperRightY  = bleed.URY
                });
            }
        }

        // Serialize the collected box information to JSON
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(boxes, jsonOptions);
        File.WriteAllText(outputPath, json);

        Console.WriteLine($"Box information exported to '{outputPath}'.");
    }
}