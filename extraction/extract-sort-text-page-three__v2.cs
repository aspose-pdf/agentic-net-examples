// Extract and Sort Text from a Specific PDF Page
//
// Loads a PDF, extracts text fragments from page three with position data, sorts them by their Y
// coordinate (top‑to‑bottom), and writes the ordered text to a plain‑text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "page3_text.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based; page 3 is at index 3
            if (pdfDoc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            // Extract text fragments with position information from page 3
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            pdfDoc.Pages[3].Accept(absorber);

            // Sort fragments by their Y coordinate (top to bottom)
            var sortedFragments = absorber.TextFragments
                                          .Cast<TextFragment>()
                                          .OrderByDescending(f => f.Rectangle?.URY ?? 0) // Upper‑right Y coordinate
                                          .ToList();

            // Write the sorted text to a plain‑text file
            using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
            {
                foreach (TextFragment fragment in sortedFragments)
                {
                    writer.WriteLine(fragment.Text);
                }
            }

            Console.WriteLine($"Extracted and sorted text from page 3 saved to '{outputTxtPath}'.");
        }
    }
}