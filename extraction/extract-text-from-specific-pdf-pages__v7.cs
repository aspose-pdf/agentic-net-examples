// Extract Text from Specific PDF Pages
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting text from pages 22 and 23 using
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
            // Ensure the document has at least 23 pages (pages are 1‑based).
            if (pdfDoc.Pages.Count < 23)
            {
                Console.Error.WriteLine("The PDF does not contain pages 22 and 23.");
                return;
            }

            // Create a TextAbsorber to collect text.
            TextAbsorber absorber = new TextAbsorber();

            // Extract text from page 22.
            pdfDoc.Pages[22].Accept(absorber);

            // Extract text from page 23 (appended to the same absorber).
            pdfDoc.Pages[23].Accept(absorber);

            // Write the combined text to the output file.
            File.WriteAllText(outputTxtPath, absorber.Text);
        }

        Console.WriteLine($"Extracted text from pages 22 and 23 saved to '{outputTxtPath}'.");
    }
}