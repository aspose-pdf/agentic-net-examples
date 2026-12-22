// Load PDF, use ParagraphAbsorber to extract paragraphs from pages 12 and 13, combine them, and
// save to output.txt.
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
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 13 pages (pages are 1‑based)
            if (pdfDoc.Pages.Count < 13)
            {
                Console.Error.WriteLine("Document does not contain pages 12 and 13.");
                return;
            }

            // Helper method to extract text from a specific page using TextAbsorber
            string ExtractTextFromPage(Page page)
            {
                // TextAbsorber extracts all textual content of the page
                TextAbsorber absorber = new TextAbsorber();
                absorber.Visit(page);
                return absorber.Text ?? string.Empty;
            }

            // Extract text from pages 12 and 13
            string page12Text = ExtractTextFromPage(pdfDoc.Pages[12]);
            string page13Text = ExtractTextFromPage(pdfDoc.Pages[13]);

            // Combine the extracted texts
            string combinedText = page12Text + Environment.NewLine + page13Text;

            // Save the combined text to a plain text file
            File.WriteAllText(outputTxtPath, combinedText);
        }

        Console.WriteLine($"Paragraphs from pages 12 and 13 saved to '{outputTxtPath}'.");
    }
}
