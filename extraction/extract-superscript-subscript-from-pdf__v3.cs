// Extract Superscript and Subscript Text from First PDF Page
//
// Loads a PDF, identifies smaller‑sized text fragments (likely superscript or subscript) on the
// first page, and saves the extracted characters to a text file.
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
        const string outputTxtPath = "extracted.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Ensure the document has at least one page
            if (pdfDoc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF does not contain any pages.");
                return;
            }

            // Use TextFragmentAbsorber to get access to individual text fragments
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

            // Apply the absorber to the first page (1‑based indexing)
            pdfDoc.Pages[1].Accept(absorber);

            // Determine a reference font size (the largest size on the page) –
            // fragments considerably smaller are usually superscript/subscript.
            double referenceFontSize = absorber.TextFragments.Count > 0
                ? absorber.TextFragments.Max(f => f.TextState.FontSize)
                : 0;

            // Collect fragments that are likely superscript or subscript
            var extracted = string.Empty;
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Heuristic: treat fragments whose font size is at least 20% smaller
                // than the reference size as superscript/subscript.
                if (referenceFontSize > 0 && fragment.TextState.FontSize < referenceFontSize * 0.8)
                {
                    extracted += fragment.Text;
                }
            }

            // Write the extracted text to a .txt file
            File.WriteAllText(outputTxtPath, extracted);
            Console.WriteLine($"Extracted superscript/subscript text saved to '{outputTxtPath}'.");
        }
    }
}
