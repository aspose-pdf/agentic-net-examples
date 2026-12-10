// Extract Image Alt Text from PDF Page and Save as JSON
//
// Loads a PDF, retrieves the alternative text of the first image on page two, and writes the
// collected alt texts to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "imageAltText.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a second page.");
                return;
            }

            Page pageTwo = doc.Pages[2];
            List<string> altTexts = new List<string>();

            // Iterate the image collection directly (not as a dictionary)
            foreach (XImage img in pageTwo.Resources.Images)
            {
                // GetAlternativeText returns a List<string>
                List<string> imgAlt = img.GetAlternativeText(pageTwo);
                if (imgAlt != null && imgAlt.Count > 0)
                {
                    altTexts.AddRange(imgAlt);
                }
                // Stop after the first image on the page (as per original intent)
                break;
            }

            // Prepare a simple object for JSON serialization
            var result = new { AltTexts = altTexts };
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"Alt text saved to '{outputPath}'.");
        }
    }
}
