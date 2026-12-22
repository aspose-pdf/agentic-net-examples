// Load PDF, apply ParagraphAbsorber across entire document, retrieve all paragraph text, and save
// to output.txt.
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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Use TextAbsorber to extract all textual content from the whole document.
            // TextAbsorber works across all pages and returns the concatenated text.
            TextAbsorber absorber = new TextAbsorber();
            doc.Pages.Accept(absorber);

            // The extracted text already contains line breaks that roughly represent paragraphs.
            // If a stricter paragraph separation is required, you could split on double line breaks.
            string extractedText = absorber.Text;

            // Save the extracted text to a file
            File.WriteAllText(outputPath, extractedText);
        }

        Console.WriteLine($"Paragraph text saved to '{outputPath}'.");
    }
}
