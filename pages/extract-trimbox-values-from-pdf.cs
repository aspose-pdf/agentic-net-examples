using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "trimboxes.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // List to hold trim box information for each page
            var trimBoxes = new List<object>();

            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                // TrimBox is an Aspose.Pdf.Rectangle
                var tb = page.TrimBox;

                // Store page number and rectangle coordinates
                trimBoxes.Add(new
                {
                    PageNumber = i,
                    TrimBox = new
                    {
                        LowerLeftX = tb.LLX,
                        LowerLeftY = tb.LLY,
                        UpperRightX = tb.URX,
                        UpperRightY = tb.URY
                    }
                });
            }

            // Serialize the list to JSON with indentation
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(trimBoxes, jsonOptions);

            // Write JSON to the output file
            File.WriteAllText(outputJsonPath, json);
            Console.WriteLine($"Trim box data saved to '{outputJsonPath}'.");
        }
    }
}