// Extract Text from PDF to TXT using TextAbsorber
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting all page text via TextAbsorber, and saving
// the result to a plain text file.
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
        const string outputTxtPath = "output.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal.
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Create a TextAbsorber to extract all text from the document.
                TextAbsorber absorber = new TextAbsorber();

                // Optional: configure extraction options (e.g., preserve formatting).
                // absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

                // Apply the absorber to all pages.
                pdfDoc.Pages.Accept(absorber);

                // Retrieve the extracted text.
                string extractedText = absorber.Text ?? string.Empty;

                // Write the text to a .txt file.
                File.WriteAllText(outputTxtPath, extractedText);
            }

            Console.WriteLine($"Text extracted to '{outputTxtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}