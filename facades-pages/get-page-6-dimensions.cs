// Get Page 6 Dimensions Using PdfPageEditor
//
// Demonstrates opening a PDF with PdfPageEditor, retrieving the width and height of page 6, and
// saving those dimensions to a JSON file.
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
        const string outputJsonPath = "page6_dimensions.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF using PdfPageEditor (Facades API)
            PdfPageEditor pageEditor = new PdfPageEditor();
            pageEditor.BindPdf(inputPdfPath);

            // Get the size of page 6. GetPageSize returns Aspose.Pdf.PageSize.
            PageSize pageSize = pageEditor.GetPageSize(6);

            // Width and height are directly available from PageSize.
            double width = pageSize.Width;
            double height = pageSize.Height;

            // Prepare an object to be serialized to JSON.
            var pageSizeInfo = new
            {
                PageNumber = 6,
                Width = width,
                Height = height
            };

            // Serialize to JSON with indentation for readability.
            string json = JsonSerializer.Serialize(pageSizeInfo, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file.
            File.WriteAllText(outputJsonPath, json);

            Console.WriteLine($"Page 6 dimensions saved to '{outputJsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
