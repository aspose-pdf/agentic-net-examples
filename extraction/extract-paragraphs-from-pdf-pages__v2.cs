// Extract Text from Specific PDF Pages and Save to File
//
// Loads a PDF, extracts the text from pages 36 and 37 using Aspose.Pdf's TextAbsorber, merges the
// content, and writes it to a plain‑text file.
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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            StringBuilder mergedText = new StringBuilder();

            // Pages are 1‑based; extract from pages 36 and 37
            for (int pageNumber = 36; pageNumber <= 37; pageNumber++)
            {
                // Guard against documents with fewer pages
                if (pageNumber > doc.Pages.Count)
                {
                    Console.Error.WriteLine($"Page {pageNumber} does not exist.");
                    continue;
                }

                // Use TextAbsorber to extract the textual content of the page
                TextAbsorber absorber = new TextAbsorber();
                absorber.Visit(doc.Pages[pageNumber]);

                // Append the extracted text (including line breaks) to the result
                mergedText.AppendLine(absorber.Text);
            }

            // Write the combined text to a plain‑text file
            File.WriteAllText(outputPath, mergedText.ToString());
        }

        Console.WriteLine($"Extracted text saved to '{outputPath}'.");
    }
}
