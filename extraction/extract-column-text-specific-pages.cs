// Extract Scaled Text from PDF Pages 5‑7
//
// The example loads a PDF, configures a TextAbsorber with a scale factor of 2.0, extracts text from
// pages 5 through 7, and saves the result to a text file.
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

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Use the constructor that accepts a formatting mode. "Pure" provides plain text without layout preservation.
            var extractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                ScaleFactor = 2.0
            };

            // Create a TextAbsorber and assign the configured options
            var absorber = new TextAbsorber
            {
                ExtractionOptions = extractionOptions
            };

            // Apply the absorber to pages 5 through 7 (1‑based indexing)
            for (int i = 5; i <= 7 && i <= doc.Pages.Count; i++)
            {
                doc.Pages[i].Accept(absorber);
            }

            // Retrieve the extracted text and write it to a file
            string extractedText = absorber.Text;
            File.WriteAllText(outputPath, extractedText);
        }

        Console.WriteLine($"Extracted text saved to '{outputPath}'.");
    }
}
