// Extract Text from a Specific PDF Page to a Text File
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting the text of page five using TextAbsorber,
// and saving the result to a .txt file.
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
        const string outputTxtPath = "page5.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 5 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document contains fewer than 5 pages.");
                return;
            }

            // Use TextAbsorber to extract text from page 5
            TextAbsorber absorber = new TextAbsorber();
            doc.Pages[5].Accept(absorber);
            string extractedText = absorber.Text ?? string.Empty;

            // Write the extracted text to a .txt file
            File.WriteAllText(outputTxtPath, extractedText);
        }

        Console.WriteLine($"Text from page 5 saved to '{outputTxtPath}'.");
    }
}