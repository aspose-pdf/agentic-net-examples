// Retrieve PDF Page Size and Rotation and Save to JSON
//
// The example opens a PDF, binds it to PdfPageEditor, extracts the size of the first page and the
// rotation of the second page, and writes this information to a formatted JSON file.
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
        const string outputJsonPath = "pageInfo.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Bind the PDF file to PdfPageEditor
        PdfPageEditor pageEditor = new PdfPageEditor();
        pageEditor.BindPdf(inputPdfPath);

        // Retrieve size of page 1 (width & height)
        var page1Size = pageEditor.GetPageSize(1); // returns System.Drawing.SizeF

        // Retrieve rotation of page 2 (in degrees)
        int page2Rotation = pageEditor.GetPageRotation(2);

        // Create an anonymous object to hold the information
        var pageInfo = new
        {
            Page1Size = new { Width = page1Size.Width, Height = page1Size.Height },
            Page2Rotation = page2Rotation
        };

        // Serialize the object to formatted JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(pageInfo, jsonOptions);

        // Write JSON to file
        File.WriteAllText(outputJsonPath, json);

        Console.WriteLine($"Page information saved to '{outputJsonPath}'.");
    }
}