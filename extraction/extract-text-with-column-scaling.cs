// Extract Text from PDF with Maximum Column Scaling
//
// Demonstrates loading a PDF, configuring TextExtractionOptions with a ScaleFactor of 10 for
// optimal column detection, extracting text from all pages, and saving the result to a text file.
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

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Create extraction options with a required formatting mode and set the scale factor.
            var extractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            {
                ScaleFactor = 10 // maximum scaling for column detection
            };

            // Create a TextAbsorber and assign the configured options.
            var absorber = new TextAbsorber
            {
                ExtractionOptions = extractionOptions
            };

            // Accept all pages of the document.
            doc.Pages.Accept(absorber);

            // Write the extracted text to a plain text file.
            File.WriteAllText(outputPath, absorber.Text);
        }

        Console.WriteLine($"Text extracted to '{outputPath}'.");
    }
}
