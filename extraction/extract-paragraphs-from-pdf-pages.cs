// Extract Text from PDF Pages 20 and 21
//
// Loads a PDF document, uses Aspose.Pdf's TextAbsorber to extract the text from pages 20 and 21,
// combines the results, and writes them to a plain‑text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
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
            // Use TextAbsorber to extract raw text from the required pages
            TextAbsorber absorber = new TextAbsorber();

            // Extract text from page 20 (1‑based indexing)
            absorber.Visit(doc.Pages[20]);

            // Extract text from page 21
            absorber.Visit(doc.Pages[21]);

            // The TextAbsorber accumulates the text of all visited pages in its Text property
            string combinedText = absorber.Text;

            // Write the combined text to the output file
            File.WriteAllText(outputPath, combinedText);
        }

        Console.WriteLine($"Paragraphs from pages 20 and 21 saved to '{outputPath}'.");
    }
}
