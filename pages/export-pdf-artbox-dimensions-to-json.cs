// Export PDF Page ArtBox Dimensions to JSON
//
// Reads a PDF, extracts the ArtBox rectangle for each page, and writes the dimensions to a JSON
// file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    // Simple DTO to hold ArtBox information for each page
    public class ArtBoxInfo
    {
        public int PageNumber { get; set; }
        public double LLX { get; set; }
        public double LLY { get; set; }
        public double URX { get; set; }
        public double URY { get; set; }
        public double Width => URX - LLX;
        public double Height => URY - LLY;
    }

    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "artbox_dimensions.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            var artBoxList = new List<ArtBoxInfo>();

            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // ArtBox is of type Aspose.Pdf.Rectangle; fully qualify to avoid ambiguity
                Aspose.Pdf.Rectangle artBox = page.ArtBox;

                ArtBoxInfo info = new ArtBoxInfo {
                    PageNumber = i,
                    LLX = artBox.LLX,
                    LLY = artBox.LLY,
                    URX = artBox.URX,
                    URY = artBox.URY
                };

                artBoxList.Add(info);
            }

            // Serialize the list to JSON with indentation for readability
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(artBoxList, jsonOptions);

            // Write JSON to the output file
            File.WriteAllText(outputJsonPath, json);
            Console.WriteLine($"ArtBox dimensions exported to '{outputJsonPath}'.");
        }
    }
}