// Extract PDF Page Dimensions to JSON
//
// Loads a PDF, reads each page's width and height, and writes the page numbers with their
// dimensions to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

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
        const string jsonPath = "pages.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load PDF document; Document implements IDisposable, so wrap in using per lifecycle rule
        using (Document doc = new Document(pdfPath))
        {
            var pageDimensions = new List<PageDimension>();

            // Aspose.Pdf uses 1‑based page indexing (page-indexing-one-based rule)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                // Width and Height are expressed in points (1/72 inch)
                double width = page.PageInfo.Width;
                double height = page.PageInfo.Height;

                pageDimensions.Add(new PageDimension
                {
                    PageNumber = i,
                    Width = width,
                    Height = height
                });
            }

            // Serialize the list to JSON with indentation
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(pageDimensions, jsonOptions);

            // Write JSON to file
            File.WriteAllText(jsonPath, json);
        }

        Console.WriteLine($"Page dimensions saved to '{jsonPath}'.");
    }

    // DTO used for JSON output
    private class PageDimension
    {
        public int PageNumber { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
    }
}