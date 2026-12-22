// Extract All Text from PDF to a Single TXT File
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting the plain text from every page using a
// TextAbsorber, and writing the concatenated result to a .txt file.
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
        const string outputTxtPath = "extracted.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // TextAbsorber extracts text from the whole document
                TextAbsorber absorber = new TextAbsorber();

                // Optional: set extraction options (e.g., pure text without formatting)
                absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

                // Apply the absorber to all pages
                pdfDoc.Pages.Accept(absorber);

                // Concatenated text from all pages
                string allText = absorber.Text ?? string.Empty;

                // Write the text to a single .txt file
                File.WriteAllText(outputTxtPath, allText);
            }

            Console.WriteLine($"Text extracted and saved to '{outputTxtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}