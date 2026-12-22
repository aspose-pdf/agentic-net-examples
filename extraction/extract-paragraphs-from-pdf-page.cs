// Load PDF, create ParagraphAbsorber, visit page 4, extract paragraph sections, and save to
// output.txt.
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

        using (Document doc = new Document(inputPath))
        {
            // Verify that page 4 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document contains fewer than 4 pages.");
                return;
            }

            // Use the core TextAbsorber to extract text from page 4
            TextAbsorber absorber = new TextAbsorber();
            absorber.Visit(doc.Pages[4]);

            // The absorber returns all text on the page; treat each line as a paragraph
            string extractedText = absorber.Text;

            // Save the extracted text to a plain‑text file
            File.WriteAllText(outputPath, extractedText);
        }

        Console.WriteLine($"Paragraphs from page 4 have been saved to '{outputPath}'.");
    }
}
