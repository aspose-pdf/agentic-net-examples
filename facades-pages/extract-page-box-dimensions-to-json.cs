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
        const string outputJsonPath = "page7_dimensions.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document to read page boxes.
        Document document = new Document(inputPdfPath);

        // Page numbers are 1‑based in Aspose.Pdf.
        const int pageNumber = 7;

        if (pageNumber < 1 || pageNumber > document.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist. Document has {document.Pages.Count} pages.");
            return;
        }

        Page page = document.Pages[pageNumber];
        Rectangle cropBox = page.CropBox;
        Rectangle mediaBox = page.MediaBox;

        var pageDimensions = new
        {
            PageNumber = pageNumber,
            CropBox = new
            {
                LLX = cropBox.LLX,
                LLY = cropBox.LLY,
                URX = cropBox.URX,
                URY = cropBox.URY
            },
            MediaBox = new
            {
                LLX = mediaBox.LLX,
                LLY = mediaBox.LLY,
                URX = mediaBox.URX,
                URY = mediaBox.URY
            }
        };

        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(pageDimensions, jsonOptions);
        File.WriteAllText(outputJsonPath, json);

        Console.WriteLine($"Page {pageNumber} dimensions saved to '{outputJsonPath}'.");
    }
}
