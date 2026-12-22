// Extract Text from Specific PDF Page
//
// Loads a PDF document, extracts the regular text from page two using Aspose.Pdf's TextAbsorber,
// and writes the result to a .txt file.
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
        const string outputPath = "page2.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the PDF has at least two pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a second page.");
                return;
            }

            // Create a TextAbsorber to collect text
            TextAbsorber absorber = new TextAbsorber();

            // Extract text from page 2 only
            doc.Pages[2].Accept(absorber);

            // Retrieve the extracted text (empty string if null)
            string extractedText = absorber.Text ?? string.Empty;

            // Write the text to a .txt file
            File.WriteAllText(outputPath, extractedText);
        }

        Console.WriteLine($"Text from page 2 saved to '{outputPath}'.");
    }
}