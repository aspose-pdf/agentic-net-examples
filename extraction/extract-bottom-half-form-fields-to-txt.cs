// Extract Bottom-Half Form Field Values to Text File
//
// The example loads a PDF, iterates through its pages and form fields, and writes the values of
// fields located in the lower half of each page to a TXT file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "fields_bottom.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        using (StreamWriter writer = new StreamWriter(outputPath))
        {
            // Iterate through all pages (1‑based indexing)
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];
                // Height of the page (upper‑right Y coordinate of MediaBox)
                double pageHeight = page.MediaBox?.URY ?? 0;

                // Examine each form field on the document
                foreach (Field field in doc.Form.Fields)
                {
                    // The field's page is given by PageIndex (0‑based). Convert to 1‑based for comparison.
                    if (field.PageIndex + 1 != pageIndex) continue;

                    // Rectangle of the field
                    Aspose.Pdf.Rectangle rect = field.Rect;

                    // Bottom‑half check: lower‑left Y coordinate is below half the page height
                    if (rect != null && rect.LLY < pageHeight / 2)
                    {
                        string value = field.Value?.ToString() ?? string.Empty;
                        writer.WriteLine($"Page {pageIndex}, Field '{field.FullName}': {value}");
                    }
                }
            }
        }

        Console.WriteLine($"Field values from bottom half saved to '{outputPath}'.");
    }
}
