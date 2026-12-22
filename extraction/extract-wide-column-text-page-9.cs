// Extract Text from Page 9 with Scale Factor
//
// Demonstrates loading a PDF, configuring TextExtractionOptions with a ScaleFactor of 10,
// extracting text from the ninth page, and saving the result to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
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
            // Load the PDF document
            using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(inputPath))
            {
                // Configure extraction options with required formatting mode
                Aspose.Pdf.Text.TextExtractionOptions extractionOptions =
                    new Aspose.Pdf.Text.TextExtractionOptions(
                        Aspose.Pdf.Text.TextExtractionOptions.TextFormattingMode.Pure);

                // Set the scale factor to 10
                extractionOptions.ScaleFactor = 10;

                // Create a TextAbsorber and assign the options
                Aspose.Pdf.Text.TextAbsorber absorber = new Aspose.Pdf.Text.TextAbsorber();
                absorber.ExtractionOptions = extractionOptions;

                // Ensure the document has at least 9 pages (1‑based indexing)
                if (doc.Pages.Count >= 9)
                {
                    // Extract text from page 9 only
                    doc.Pages[9].Accept(absorber);
                }
                else
                {
                    Console.Error.WriteLine("The document contains fewer than 9 pages.");
                    return;
                }

                // Save the extracted text to a .txt file
                File.WriteAllText(outputPath, absorber.Text);
                Console.WriteLine($"Extracted text saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}