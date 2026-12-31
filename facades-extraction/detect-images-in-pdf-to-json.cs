// Detect Images in PDF Using PdfExtractor
//
// Loads a PDF, uses Aspose.Pdf's PdfExtractor to check whether the document contains any images,
// and writes the detection result to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "result.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        bool hasImages;

        // Ensure the PdfExtractor is disposed correctly.
        using (PdfExtractor extractor = new PdfExtractor())
        {
            extractor.BindPdf(inputPdfPath);
            // The ExtractImageMode property does not exist in recent Aspose.Pdf versions.
            // Calling ExtractImage() extracts all images by default.
            extractor.ExtractImage();

            // HasNextImage() returns true if at least one image was extracted.
            hasImages = extractor.HasNextImage();
        }

        var result = new { hasImages };
        string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(outputJsonPath, json);

        Console.WriteLine($"Detection result saved to '{outputJsonPath}'.");
    }
}
