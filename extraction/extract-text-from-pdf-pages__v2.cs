// Load PDF, use ParagraphAbsorber to extract paragraphs from pages 16 and 17, merge texts, and save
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
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "output.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // TextAbsorber extracts plain text from the specified pages.
            TextAbsorber absorber = new TextAbsorber();

            // Pages are 1‑based; extract from pages 16 and 17.
            absorber.Visit(pdfDoc.Pages[16]);
            absorber.Visit(pdfDoc.Pages[17]);

            // The absorber now contains the concatenated text of the visited pages.
            string mergedText = absorber.Text;

            // Write the merged text to a plain‑text file.
            File.WriteAllText(outputTxtPath, mergedText);
        }

        Console.WriteLine($"Paragraphs from pages 16‑17 saved to '{outputTxtPath}'.");
    }
}
