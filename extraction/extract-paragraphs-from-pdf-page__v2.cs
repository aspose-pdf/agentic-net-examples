// Extract Text from a Specific PDF Page
//
// Loads a PDF, extracts text fragments from page 22 using TextFragmentAbsorber, and writes the
// extracted lines to an output text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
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

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify that page 22 exists (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 22)
                {
                    Console.Error.WriteLine("The document contains fewer than 22 pages.");
                    return;
                }

                // Use TextFragmentAbsorber to extract the textual content of page 22.
                // ParagraphAbsorber is not part of the core API for page.Accept; the correct absorber
                // for extracting text fragments is TextFragmentAbsorber.
                TextFragmentAbsorber absorber = new TextFragmentAbsorber();
                doc.Pages[22].Accept(absorber);

                // Gather extracted text fragments (each fragment corresponds to a piece of text on the page).
                List<string> extractedLines = new List<string>();
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    extractedLines.Add(fragment.Text);
                }

                // Write the extracted text to the output file.
                File.WriteAllLines(outputPath, extractedLines);
                Console.WriteLine($"Successfully extracted {extractedLines.Count} text fragments to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
