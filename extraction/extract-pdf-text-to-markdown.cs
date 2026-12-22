// Extract PDF Text to Markdown
//
// Shows how to load a PDF with Aspose.Pdf, extract its plain text using TextAbsorber, and save the
// result as a markdown (.md) file.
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
        const string outputPath = "output.md";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Extract all text from the document
                TextAbsorber absorber = new TextAbsorber
                {
                    // Use pure text formatting to avoid layout artifacts
                    ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
                };
                doc.Pages.Accept(absorber);
                string extractedText = absorber.Text;

                // Save the extracted text as a markdown file
                File.WriteAllText(outputPath, extractedText);
            }

            Console.WriteLine($"Text extracted to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}