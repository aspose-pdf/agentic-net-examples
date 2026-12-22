// Extract Paragraphs from a Specific PDF Page
//
// Loads a PDF, uses a TextFragmentAbsorber to capture paragraph‑like text on page 15, and writes
// the extracted paragraphs to a text file.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 15 pages
            if (pdfDoc.Pages.Count < 15)
            {
                Console.Error.WriteLine("The document contains fewer than 15 pages.");
                return;
            }

            // Use TextFragmentAbsorber to capture paragraph‑like text fragments
            TextFragmentAbsorber fragmentAbsorber = new TextFragmentAbsorber();

            // Apply the absorber to page 15 (Aspose.Pdf uses 1‑based indexing)
            pdfDoc.Pages[15].Accept(fragmentAbsorber);

            // Open the output file for writing
            using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
            {
                // Iterate over extracted text fragments (each corresponds to a paragraph of text)
                foreach (TextFragment fragment in fragmentAbsorber.TextFragments)
                {
                    writer.WriteLine(fragment.Text);
                }
            }

            Console.WriteLine($"Extracted paragraphs from page 15 saved to '{outputTxtPath}'.");
        }
    }
}
