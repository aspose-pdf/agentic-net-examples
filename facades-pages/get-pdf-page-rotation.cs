// Get Rotation Angle of a PDF Page
//
// Demonstrates loading a PDF with PdfPageEditor, retrieving the rotation angle of page 4, and
// saving the result to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "page4_rotation.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // PdfPageEditor does NOT implement IDisposable; do NOT wrap in using.
        PdfPageEditor pageEditor = new PdfPageEditor();
        pageEditor.BindPdf(inputPdfPath);

        // Page numbers are 1‑based. Retrieve rotation for page 4.
        int rotationAngle = pageEditor.GetPageRotation(4);

        // Prepare JSON payload.
        var payload = new
        {
            Page = 4,
            Rotation = rotationAngle
        };

        // Serialize to JSON and write to file.
        string json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
        using (FileStream fs = new FileStream(outputJsonPath, FileMode.Create, FileAccess.Write, FileShare.None))
        using (StreamWriter writer = new StreamWriter(fs))
        {
            writer.Write(json);
        }

        // Release the PDF binding.
        pageEditor.Close();

        Console.WriteLine($"Page 4 rotation ({rotationAngle}°) saved to '{outputJsonPath}'.");
    }
}