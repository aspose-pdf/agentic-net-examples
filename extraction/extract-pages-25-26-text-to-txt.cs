// Extract Paragraphs from Specific PDF Pages and Save to Text File
//
// Loads a PDF, extracts the text (paragraphs) from pages 25 and 26 using Aspose.Pdf's
// TextFragmentAbsorber, combines the content, and writes it to a plain .txt file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // TextFragmentAbsorber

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Extract text from page 25
            var absorber25 = new TextFragmentAbsorber();
            pdfDoc.Pages[25].Accept(absorber25);
            string page25Text = absorber25.Text ?? string.Empty;

            // Extract text from page 26
            var absorber26 = new TextFragmentAbsorber();
            pdfDoc.Pages[26].Accept(absorber26);
            string page26Text = absorber26.Text ?? string.Empty;

            // Combine the texts from both pages
            string combinedText = string.Join(Environment.NewLine, page25Text, page26Text);

            // Save the combined text to a plain .txt file
            File.WriteAllText(outputTxtPath, combinedText);
        }

        Console.WriteLine($"Paragraphs from pages 25 and 26 saved to '{outputTxtPath}'.");
    }
}
