// Extract Image Alt Text from First Two PDF Pages
//
// The example opens a PDF, iterates over images on pages 1 and 2, retrieves each image's
// alternative text, and outputs the collected texts as a JSON array.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using System.Text.Json;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Collect alternative text from images on pages 1 and 2
        List<string> altTexts = new List<string>();

        using (Document doc = new Document(inputPath))
        {
            // Ensure we only process up to the available page count
            int pagesToProcess = Math.Min(2, doc.Pages.Count);

            // Pages are 1‑based (Aspose.Pdf rule)
            for (int i = 1; i <= pagesToProcess; i++)
            {
                Page page = doc.Pages[i];

                // Iterate through all images on the page
                foreach (XImage img in page.Resources.Images)
                {
                    // GetAlternativeText returns a List<string>
                    List<string> alts = img.GetAlternativeText(page);
                    string alt = (alts != null && alts.Count > 0) ? alts[0] : string.Empty;
                    altTexts.Add(alt);
                }
            }
        }

        // Serialize the list as a JSON array and output it
        string json = JsonSerializer.Serialize(altTexts);
        Console.WriteLine(json);
    }
}
