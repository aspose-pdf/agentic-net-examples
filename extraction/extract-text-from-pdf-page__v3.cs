// Extract Text from a Specific PDF Page
//
// Loads a PDF, verifies it has at least 19 pages, extracts all text fragments from page 19 using
// Aspose.Pdf, and writes the extracted content to a text file.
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
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 19 pages (pages are 1‑based)
            if (doc.Pages.Count < 19)
            {
                Console.Error.WriteLine("The document has fewer than 19 pages.");
                return;
            }

            // Use TextFragmentAbsorber to collect all text fragments on the page
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages[19].Accept(absorber);

            // Write each fragment's text to the output file (one line per fragment)
            using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
            {
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    writer.WriteLine(fragment.Text);
                }
            }

            Console.WriteLine($"Extracted text from page 19 saved to '{outputTxtPath}'.");
        }
    }
}
