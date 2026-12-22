// Extract Text from Specific PDF Pages
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting the text of pages 28 and 29 using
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
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "output.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Verify that the document has at least 29 pages (1‑based indexing).
            if (pdfDoc.Pages.Count < 29)
            {
                Console.Error.WriteLine("The PDF does not contain pages 28 and 29.");
                return;
            }

            // TextAbsorber extracts text; it can be reused for multiple pages.
            TextAbsorber absorber = new TextAbsorber();

            // Extract text from page 28.
            pdfDoc.Pages[28].Accept(absorber);
            // Extract text from page 29.
            pdfDoc.Pages[29].Accept(absorber);

            // Combine the extracted text (absorber.Text already contains both pages' text).
            string combinedText = absorber.Text ?? string.Empty;

            // Write the combined result to a text file.
            File.WriteAllText(outputTxtPath, combinedText);
        }

        Console.WriteLine($"Text from pages 28 and 29 saved to '{outputTxtPath}'.");
    }
}