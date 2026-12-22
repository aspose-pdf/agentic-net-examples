// Extract Raw Text from PDF Page 3
//
// Demonstrates loading a PDF, extracting the raw text of page 3 using Aspose.Pdf's TextAbsorber in
// Raw formatting mode, and saving the result to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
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
            // Load the PDF document inside a using block for deterministic disposal.
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least three pages (Aspose.Pdf uses 1‑based indexing).
                if (doc.Pages.Count < 3)
                {
                    Console.Error.WriteLine("The document does not contain a page 3.");
                    return;
                }

                // Use TextAbsorber with Raw formatting mode to get the raw text of page 3.
                var absorber = new TextAbsorber();
                absorber.ExtractionOptions = new TextExtractionOptions(
                    TextExtractionOptions.TextFormattingMode.Raw);

                // Extract text from page 3.
                doc.Pages[3].Accept(absorber);
                string extractedText = absorber.Text;

                // Write the extracted text to the output file.
                File.WriteAllText(outputPath, extractedText, Encoding.UTF8);
            }

            Console.WriteLine($"Text from page 3 saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
