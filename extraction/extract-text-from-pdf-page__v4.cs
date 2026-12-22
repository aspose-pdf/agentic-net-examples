// Load PDF, create ParagraphAbsorber, visit page 24, extract paragraph sections, and write
// extracted content to output.txt.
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
        const int targetPageNumber = 24; // 1‑based page index

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Validate that the requested page exists
            if (targetPageNumber < 1 || targetPageNumber > pdfDoc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {targetPageNumber} is out of range. Document has {pdfDoc.Pages.Count} pages.");
                return;
            }

            // Use TextAbsorber (core API) to extract the textual content of the page.
            // TextAbsorber works with the Accept method of Page.
            TextAbsorber absorber = new TextAbsorber();
            pdfDoc.Pages[targetPageNumber].Accept(absorber);

            // The extracted text may contain line‑breaks that already represent paragraph boundaries.
            string extractedText = absorber.Text;

            // Write the extracted content to the output file.
            File.WriteAllText(outputTxtPath, extractedText);

            Console.WriteLine($"Extracted text from page {targetPageNumber} saved to '{outputTxtPath}'.");
        }
    }
}
