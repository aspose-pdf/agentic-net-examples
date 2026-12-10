// Extract Trim Box Size of a PDF Page
//
// Demonstrates how to load a PDF with PdfPageEditor, retrieve the Trim box dimensions of page 2,
// and save the width and height to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using System.Drawing; // for Rectangle
using Aspose.Pdf.Facades;

class TrimBoxInfo
{
    public double Width { get; set; }
    public double Height { get; set; }
}

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "trimBoxPage2.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // PdfPageEditor implements IDisposable – wrap it in a using block.
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Load the PDF document.
            editor.BindPdf(inputPdfPath);

            // Ensure the requested page exists (pages are 1‑based).
            int totalPages = editor.GetPages();
            int pageNumber = Math.Min(2, totalPages);

            // Get the Trim box of the selected page. The box name is a string.
            // GetPageBoxSize returns a System.Drawing.Rectangle (X, Y, Width, Height).
            Rectangle trimRect = editor.GetPageBoxSize(pageNumber, "trim");

            // Width and Height are already provided by the Rectangle.
            double width = trimRect.Width;
            double height = trimRect.Height;

            // Prepare the data object.
            TrimBoxInfo info = new TrimBoxInfo
            {
                Width = width,
                Height = height
            };

            // Serialize to JSON.
            string json = JsonSerializer.Serialize(info, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to file.
            File.WriteAllText(outputJsonPath, json);
        }

        Console.WriteLine($"Trim box dimensions of page 2 saved to '{outputJsonPath}'.");
    }
}
