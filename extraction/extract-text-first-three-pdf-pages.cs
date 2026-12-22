// Extract Text from First Three PDF Pages
//
// Shows how to load a PDF with Aspose.Pdf, extract text from the first up to three pages using
// TextAbsorber, concatenate the extracted text, and save it to a .txt file.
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

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Determine how many pages to process (max 3 or total pages)
                int pagesToExtract = Math.Min(3, doc.Pages.Count);

                // TextAbsorber extracts text from pages
                TextAbsorber absorber = new TextAbsorber();

                // Extract text from pages 1 through pagesToExtract (1‑based indexing)
                for (int i = 1; i <= pagesToExtract; i++)
                {
                    doc.Pages[i].Accept(absorber);
                }

                // Concatenated text from the selected pages
                string concatenatedText = absorber.Text;

                // Save the text to a .txt file
                File.WriteAllText(outputPath, concatenatedText);
            }

            Console.WriteLine($"Extracted text saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}