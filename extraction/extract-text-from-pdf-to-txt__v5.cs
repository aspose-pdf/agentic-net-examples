// Extract Text from PDF and Save to File
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting all textual content using TextAbsorber,
// and writing the result to a plain text file.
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
        const string outputPath = "Output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPath))
            {
                // Use TextAbsorber to extract all text from the document
                TextAbsorber absorber = new TextAbsorber();
                // Optional: configure extraction options if needed
                // absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
                pdfDoc.Pages.Accept(absorber);
                string extractedText = absorber.Text ?? string.Empty;

                // Save the extracted text to a plain text file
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