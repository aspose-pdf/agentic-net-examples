// Extract First Image Alt Text from PDF
//
// Loads a PDF, finds the first image on any page, retrieves its alternative (alt) text, and writes
// that text to a plain‑text file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputTxtPath = "image_alt_text.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            string altText = string.Empty;
            bool found = false;

            // Iterate pages (1‑based indexing) and images to get the first image's alt text
            for (int i = 1; i <= doc.Pages.Count && !found; i++)
            {
                Page page = doc.Pages[i];
                foreach (XImage img in page.Resources.Images)
                {
                    // GetAlternativeText now returns a List<string> (multiple alt texts per image)
                    List<string> altTexts = img.GetAlternativeText(page);
                    altText = (altTexts != null && altTexts.Count > 0) ? altTexts[0] : string.Empty;
                    found = true;
                    break; // exit inner foreach
                }
            }

            // Write the retrieved alt text (or an empty string) to the output text file
            File.WriteAllText(outputTxtPath, altText);
            Console.WriteLine($"Alt text written to '{outputTxtPath}'.");
        }
    }
}
