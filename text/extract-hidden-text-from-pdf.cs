// Extract Hidden Text from PDF
//
// Loads a PDF, uses Aspose.Pdf's TextAbsorber with raw formatting to extract all text including
// hidden content, writes the extracted text to a file, and saves the (unchanged) PDF to a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string textOutputPath = "extracted_text.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Set up a TextAbsorber to capture all text, including hidden text
            TextAbsorber absorber = new TextAbsorber
            {
                ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Raw)
            };

            // Apply the absorber to all pages
            pdfDoc.Pages.Accept(absorber);

            // Write the extracted text to a file
            File.WriteAllText(textOutputPath, absorber.Text ?? string.Empty);
            Console.WriteLine($"Extracted text saved to '{textOutputPath}'.");

            // Save the (unchanged) PDF to a new file
            pdfDoc.Save(outputPdfPath);
            Console.WriteLine($"PDF saved to '{outputPdfPath}'.");
        }
    }
}