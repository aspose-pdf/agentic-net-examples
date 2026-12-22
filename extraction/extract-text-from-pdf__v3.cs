// Extract Text from PDF using TextAbsorber
//
// Loads a PDF document, extracts all textual content with Aspose.Pdf's TextAbsorber, and saves the
// result to a plain text file.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Create a TextAbsorber to extract all text from the document
                TextAbsorber absorber = new TextAbsorber();

                // Apply the absorber to all pages
                doc.Pages.Accept(absorber);

                // Retrieve the extracted text
                string extractedText = absorber.Text;

                // Write the text to the output file
                File.WriteAllText(outputPath, extractedText);
            }

            Console.WriteLine($"Text extracted and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}