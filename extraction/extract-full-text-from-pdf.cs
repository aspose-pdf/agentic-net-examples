// Extract Full Text from PDF and Save to File
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting all plain text using TextAbsorber, and
// writing the result to a text file.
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
        const string inputPdfPath = "input.pdf";
        const string outputTextPath = "FullText.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Use TextAbsorber to extract all text from the document
            TextAbsorber absorber = new TextAbsorber
            {
                // Optional: configure extraction options (e.g., pure text without formatting)
                ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            };

            // Apply the absorber to all pages
            pdfDoc.Pages.Accept(absorber);

            // Retrieve the extracted text
            string fullText = absorber.Text ?? string.Empty;

            // Write the extracted text to the output file
            File.WriteAllText(outputTextPath, fullText);
        }

        Console.WriteLine($"Text extracted and saved to '{outputTextPath}'.");
    }
}