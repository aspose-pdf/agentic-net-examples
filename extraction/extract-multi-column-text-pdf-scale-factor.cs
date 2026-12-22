// Load PDF, set TextAbsorber.ExtractionOptions.ScaleFactor to 0.5 for multi-column extraction,
// accept all pages, and write to output.txt.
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
            // Create extraction options – a formatting mode must be supplied (e.g., Pure)
            var extractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                ScaleFactor = 0.5
            };

            // Create a TextAbsorber and assign the configured options
            var absorber = new TextAbsorber
            {
                ExtractionOptions = extractionOptions
            };

            // Apply the absorber to all pages of the document
            doc.Pages.Accept(absorber);

            // Write the extracted text to the output file
            File.WriteAllText(outputPath, absorber.Text);
        }

        Console.WriteLine($"Text extracted to '{outputPath}'.");
    }
}
