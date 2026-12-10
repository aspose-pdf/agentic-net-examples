// Retrieve PDF Page Size, Rotation, and MediaBox
//
// Demonstrates how to open a PDF, bind it to PdfPageEditor, and extract the size of page 8, the
// rotation of page 9, and the media box of page 10, then save the information as JSON.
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
        const string outputJsonPath = "pageInfo.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Bind the document to PdfPageEditor (PdfPageEditor does NOT implement IDisposable)
            PdfPageEditor pageEditor = new PdfPageEditor();
            pageEditor.BindPdf(doc);

            // Retrieve page 8 size (width & height)
            // PdfPageEditor uses 1‑based page numbers
            Aspose.Pdf.PageSize sizePage8 = pageEditor.GetPageSize(8);

            // Retrieve page 9 rotation (in degrees)
            int rotationPage9 = pageEditor.GetPageRotation(9);

            // Retrieve page 10 media box (rectangle coordinates)
            // The GetPageMediaBox method does not exist; use the Document API instead.
            Aspose.Pdf.Rectangle mediaBoxPage10 = doc.Pages[10].MediaBox;

            // Prepare an object to be serialized to JSON
            var pageInfo = new
            {
                Page8Size = new
                {
                    Width = sizePage8.Width,
                    Height = sizePage8.Height
                },
                Page9Rotation = rotationPage9,
                Page10MediaBox = new
                {
                    LLX = mediaBoxPage10.LLX,
                    LLY = mediaBoxPage10.LLY,
                    URX = mediaBoxPage10.URX,
                    URY = mediaBoxPage10.URY
                }
            };

            // Serialize with indentation for readability
            string json = JsonSerializer.Serialize(pageInfo, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputJsonPath, json);
        }

        Console.WriteLine($"Page information saved to '{outputJsonPath}'.");
    }
}
