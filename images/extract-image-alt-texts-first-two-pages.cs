// Extract Image Alt Texts from First Two PDF Pages
//
// The example opens a PDF, reads the alternative text of each image on pages 1 and 2, and writes
// the page number, image index, and alt text to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "image_alt_texts.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPdfPath))
            {
                // Determine how many pages we can process (max 2)
                int pagesToProcess = Math.Min(2, doc.Pages.Count);
                if (pagesToProcess == 0)
                {
                    Console.WriteLine("Document contains no pages.");
                    return;
                }

                using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
                {
                    // Write CSV header
                    writer.WriteLine("Page,ImageIndex,AltText");

                    // Process pages 1 and 2 (1‑based indexing)
                    for (int pageNum = 1; pageNum <= pagesToProcess; pageNum++)
                    {
                        Page page = doc.Pages[pageNum];
                        int imageIndex = 0;

                        // Iterate over each image resource on the page
                        foreach (XImage img in page.Resources.Images)
                        {
                            imageIndex++;

                            // Get the alternative text; the API returns a List<string>
                            List<string> altTexts = img.GetAlternativeText(page);
                            string altText = (altTexts != null && altTexts.Count > 0)
                                ? string.Join("; ", altTexts)
                                : string.Empty;

                            // Escape CSV‑special characters if needed
                            if (altText.Contains('"') || altText.Contains(',') || altText.Contains('\n'))
                            {
                                altText = $"\"{altText.Replace("\"", "\"\"")}\"";
                            }

                            writer.WriteLine($"{pageNum},{imageIndex},{altText}");
                        }
                    }
                }

                Console.WriteLine($"Alt texts extracted to '{outputCsvPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
