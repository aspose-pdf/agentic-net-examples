// Extract Image Alt Text from PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, access page 6, retrieve the alternative text of the
// first image on that page, and write it to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "image_alt_text.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Verify that page 6 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("The document has fewer than 6 pages.");
                return;
            }

            // Get page 6
            Page pageSix = doc.Pages[6];

            // Retrieve the alternative text of the first image on page 6
            string altText = string.Empty;
            foreach (XImage img in pageSix.Resources.Images)
            {
                // GetAlternativeText returns a List<string>. Take the first entry if any.
                altText = img.GetAlternativeText(pageSix)?.FirstOrDefault() ?? string.Empty;
                // Stop after the first image (adjust logic if multiple images are needed)
                break;
            }

            // Write the alt text to a text file
            File.WriteAllText(outputTxtPath, altText);
        }

        Console.WriteLine($"Alt text extracted and saved to '{outputTxtPath}'.");
    }
}
