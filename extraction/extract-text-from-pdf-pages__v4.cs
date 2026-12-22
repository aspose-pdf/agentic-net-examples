// Extract Text from First Three PDF Pages
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting text from pages 1‑3 using TextAbsorber,
// and saving the concatenated result to a .txt file.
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
        const string pdfPath = "input.pdf";
        const string txtPath = "output.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Ensure the document has at least three pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The PDF contains fewer than three pages.");
                return;
            }

            // TextAbsorber extracts text; configure if needed
            TextAbsorber absorber = new TextAbsorber
            {
                ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            };

            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= 3; i++)
            {
                doc.Pages[i].Accept(absorber);
            }

            // Concatenated text from pages 1‑3
            string extractedText = absorber.Text ?? string.Empty;

            // Write the text to a .txt file
            File.WriteAllText(txtPath, extractedText);
            Console.WriteLine($"Extracted text saved to '{txtPath}'.");
        }
    }
}