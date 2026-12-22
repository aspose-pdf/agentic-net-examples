// Extract Paragraph‑like Text from a Specific PDF Page
//
// Loads a PDF, verifies it has at least eight pages, uses a TextFragmentAbsorber to collect
// paragraph‑style text fragments from page 8, and writes the extracted text to a .txt file.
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
            // Verify the document has at least 8 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("The document contains fewer than 8 pages.");
                return;
            }

            // Use TextFragmentAbsorber to collect text fragments (paragraph‑like structures)
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages[8].Accept(absorber);

            // Write each extracted fragment (treated as a paragraph) to the output text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    string text = fragment.Text ?? string.Empty;
                    writer.WriteLine(text);
                }
            }
        }

        Console.WriteLine($"Paragraph‑like text from page 8 has been saved to '{outputPath}'.");
    }
}
