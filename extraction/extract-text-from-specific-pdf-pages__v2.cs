// Extract Text from Specific PDF Pages
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting text from page 1 and page 3 using the
// default TextAbsorber, and saving the combined result to a text file.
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
        using (Document doc = new Document(inputPdfPath))
        {
            // Extract text from page 1
            TextAbsorber absorberPage1 = new TextAbsorber(); // default settings
            doc.Pages[1].Accept(absorberPage1);
            string textPage1 = absorberPage1.Text;

            // Extract text from page 3 (if it exists)
            string textPage3 = string.Empty;
            if (doc.Pages.Count >= 3)
            {
                TextAbsorber absorberPage3 = new TextAbsorber(); // default settings
                doc.Pages[3].Accept(absorberPage3);
                textPage3 = absorberPage3.Text;
            }
            else
            {
                Console.Error.WriteLine("The document has fewer than 3 pages; page 3 will be skipped.");
            }

            // Combine extracted texts
            string combinedText = textPage1 + Environment.NewLine + textPage3;

            // Save the combined text to a .txt file
            File.WriteAllText(outputTxtPath, combinedText);
        }

        Console.WriteLine($"Text from pages 1 and 3 saved to '{outputTxtPath}'.");
    }
}