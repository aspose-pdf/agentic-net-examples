// Get Rotation Angle of PDF Page Using PdfPageEditor
//
// Demonstrates how to load a PDF, retrieve the rotation angle of page 10 with PdfPageEditor, and
// save the result to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "page10_rotation.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Bind the PDF to the editor (no need for a Document instance here)
            PdfPageEditor pageEditor = new PdfPageEditor();
            pageEditor.BindPdf(inputPdfPath);

            // Page numbers are 1‑based; get rotation of page 10
            int rotationAngle = pageEditor.GetPageRotation(10);

            // Prepare JSON payload
            var payload = new
            {
                Page = 10,
                Rotation = rotationAngle
            };
            string json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to file
            File.WriteAllText(outputJsonPath, json);
            Console.WriteLine($"Rotation angle saved to '{outputJsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}