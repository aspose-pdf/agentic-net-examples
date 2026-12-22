// Extract Text from Specific PDF Pages
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting text from pages 26 and 27 using
// TextAbsorber, and saving the combined result to a text file.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // ---- Extract text from page 26 ----
            var absorber26 = new TextAbsorber
            {
                ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            };
            pdfDoc.Pages[26].Accept(absorber26);
            string page26Text = absorber26.Text;

            // ---- Extract text from page 27 ----
            var absorber27 = new TextAbsorber
            {
                ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            };
            pdfDoc.Pages[27].Accept(absorber27);
            string page27Text = absorber27.Text;

            // Combine the extracted texts
            string combinedText = page26Text + Environment.NewLine + page27Text;

            // Write the combined result to output.txt
            File.WriteAllText(outputTxtPath, combinedText);
        }

        Console.WriteLine($"Text from pages 26 and 27 saved to '{outputTxtPath}'.");
    }
}
