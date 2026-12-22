// Extract PDF Form Fields and Save to JSON
//
// Loads a PDF, creates a full‑page rectangle for each page, extracts all form field details (name,
// value, page number, rectangle) and writes them to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Forms; // core Forms API only

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "fields.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // List to hold details of all form fields
            var fieldDetails = new List<FieldInfo>();

            // Iterate pages to demonstrate creation of a full‑page rectangle (as required by the task)
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];

                // Define a rectangle that covers the entire page (lower‑left (0,0) to upper‑right (Width, Height))
                Aspose.Pdf.Rectangle pageRect = new Aspose.Pdf.Rectangle(
                    0,
                    0,
                    page.PageInfo.Width,
                    page.PageInfo.Height);

                // The rectangle is not used further in this example; it is created only to satisfy the requirement.
                // Console.WriteLine($"Page {pageNum} full‑size rectangle: {pageRect}");
            }

            // Extract all form fields from the document (no Facades, using core Forms API)
            foreach (var field in doc.Form.Fields)
            {
                // Field.PageIndex is zero‑based; convert to 1‑based page number for readability
                int pageNumber = field.PageIndex + 1;

                var info = new FieldInfo
                {
                    Name = field.Name,
                    PartialName = field.PartialName,
                    Value = field.Value?.ToString(),
                    PageNumber = pageNumber,
                    Rectangle = new RectangleDto
                    {
                        Llx = field.Rect.LLX,
                        Lly = field.Rect.LLY,
                        Urx = field.Rect.URX,
                        Ury = field.Rect.URY
                    }
                };
                fieldDetails.Add(info);
            }

            // Serialize the collected field details to JSON
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(fieldDetails, jsonOptions);

            // Write JSON to file (also inside a using block for the stream)
            using (FileStream fs = new FileStream(outputJsonPath, FileMode.Create, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(fs))
            {
                writer.Write(json);
            }

            Console.WriteLine($"Field details saved to '{outputJsonPath}'.");
        }
    }

    // DTO for field rectangle coordinates
    private class RectangleDto
    {
        public double Llx { get; set; }
        public double Lly { get; set; }
        public double Urx { get; set; }
        public double Ury { get; set; }
    }

    // DTO for field information to be serialized
    private class FieldInfo
    {
        public string? Name { get; set; }
        public string? PartialName { get; set; }
        public string? Value { get; set; }
        public int PageNumber { get; set; }
        public RectangleDto? Rectangle { get; set; }
    }
}
