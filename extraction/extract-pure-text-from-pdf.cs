// Extract Pure Text from PDF and Remove Line Breaks
//
// Shows how to load a PDF with Aspose.Pdf, extract each page's text in pure mode, strip line
// breaks, and write the cleaned content to a text file.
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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Prepare the output text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // Extraction options: Pure formatting (no layout, just characters)
                TextExtractionOptions extractionOptions = new TextExtractionOptions(
                    TextExtractionOptions.TextFormattingMode.Pure);

                // Process each page individually
                for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
                {
                    // Use TextAbsorber with the pure‑mode extraction options
                    TextAbsorber absorber = new TextAbsorber();
                    absorber.ExtractionOptions = extractionOptions;
                    absorber.Visit(doc.Pages[pageIndex]);

                    // Extracted text for the current page
                    string pageText = absorber.Text ?? string.Empty;

                    // Remove line breaks to produce a single line of text per page
                    string cleanedText = pageText.Replace("\r", "").Replace("\n", " ");

                    // Write the cleaned text to the output file
                    writer.WriteLine(cleanedText);
                }
            }
        }

        Console.WriteLine($"Text extraction completed. Output written to '{outputPath}'.");
    }
}
