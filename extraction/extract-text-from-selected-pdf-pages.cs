// Extract Text from Selected PDF Pages
//
// Demonstrates loading a PDF, extracting the text of specific pages (2 and 4) with Aspose.Pdf's
// TextAbsorber, concatenating the results, and saving them to a plain‑text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            StringBuilder combinedText = new StringBuilder();

            // Pages are 1‑based; we need pages 2 and 4
            int[] pagesToExtract = { 2, 4 };

            foreach (int pageNumber in pagesToExtract)
            {
                // Guard against missing pages
                if (pageNumber > doc.Pages.Count)
                {
                    Console.Error.WriteLine($"Page {pageNumber} does not exist.");
                    continue;
                }

                // NOTE: In some Aspose.Pdf versions the ParagraphAbsorber class does not expose a
                //       Paragraphs collection. To keep the code compilable across all supported
                //       versions we fall back to TextAbsorber, which extracts the raw text of the
                //       page. The extracted text can be treated as a collection of paragraphs.
                TextAbsorber absorber = new TextAbsorber();
                absorber.Visit(doc.Pages[pageNumber]);

                // Append the extracted text (including line‑breaks) to the result.
                combinedText.AppendLine(absorber.Text);
            }

            // Save the combined text to a plain‑text file
            File.WriteAllText(outputPath, combinedText.ToString());
        }

        Console.WriteLine($"Extracted text saved to '{outputPath}'.");
    }
}
