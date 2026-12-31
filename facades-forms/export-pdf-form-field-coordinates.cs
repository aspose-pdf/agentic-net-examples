// Export PDF Form Field Coordinates to JSON
//
// Loads a PDF, iterates through its form fields, extracts each field's rectangle coordinates, and
// writes them to a formatted JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string jsonPath = "coordinates.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document (no need for the Form facade to read field rectangles)
        Document doc = new Document(pdfPath);

        // Prepare a dictionary to hold field name -> rectangle DTO
        var fieldCoordinates = new Dictionary<string, RectangleDto>();

        // Iterate over all form fields in the document
        foreach (var field in doc.Form.Fields)
        {
            // Some fields may not have a rectangle (unlikely for form fields, but guard anyway)
            if (field?.Rect == null)
                continue;

            var rect = field.Rect; // Aspose.Pdf.Rectangle
            fieldCoordinates[field.FullName ?? field.Name] = new RectangleDto
            {
                LowerLeftX = rect.LLX,
                LowerLeftY = rect.LLY,
                UpperRightX = rect.URX,
                UpperRightY = rect.URY
            };
        }

        // Serialize the dictionary to formatted JSON
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(fieldCoordinates, jsonOptions);
        File.WriteAllText(jsonPath, json);

        Console.WriteLine($"Field coordinates exported to '{jsonPath}'.");
    }

    // DTO representing rectangle coordinates for JSON output
    private class RectangleDto
    {
        public double LowerLeftX { get; set; }
        public double LowerLeftY { get; set; }
        public double UpperRightX { get; set; }
        public double UpperRightY { get; set; }
    }
}
