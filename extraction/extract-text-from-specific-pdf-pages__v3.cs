// Load PDF, extract text from pages 11 and 12 using TextAbsorber with default configuration, and
// write combined output to output.txt.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 12 pages (Aspose.Pdf uses 1‑based indexing).
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("Document does not contain pages 11 and 12.");
                return;
            }

            // Extract text from page 11.
            TextAbsorber absorber11 = new TextAbsorber();               // default configuration
            doc.Pages[11].Accept(absorber11);
            string text11 = absorber11.Text ?? string.Empty;

            // Extract text from page 12.
            TextAbsorber absorber12 = new TextAbsorber();               // default configuration
            doc.Pages[12].Accept(absorber12);
            string text12 = absorber12.Text ?? string.Empty;

            // Combine the extracted texts.
            string combinedText = text11 + Environment.NewLine + text12;

            // Write the combined output to a text file.
            File.WriteAllText(outputPath, combinedText);
        }

        Console.WriteLine($"Extracted text from pages 11 and 12 saved to '{outputPath}'.");
    }
}