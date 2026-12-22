// Extract Text from Specific PDF Pages
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting text from pages 14 to 16 using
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // TextAbsorber collects extracted text
            TextAbsorber absorber = new TextAbsorber();

            // Extract text from pages 14 to 16 (1‑based indexing)
            for (int pageNum = 14; pageNum <= 16 && pageNum <= doc.Pages.Count; pageNum++)
            {
                doc.Pages[pageNum].Accept(absorber);
            }

            // Combine the extracted text
            string extractedText = absorber.Text ?? string.Empty;

            // Write the combined result to a text file
            File.WriteAllText(outputPath, extractedText);
        }

        Console.WriteLine($"Extracted text saved to '{outputPath}'.");
    }
}