// Load the PDF, extract superscript and subscript text from page two, and save to a txt file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Text;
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

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least two pages.
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a second page.");
                return;
            }

            // Use TextFragmentAbsorber (not TextAbsorber) to get access to TextFragments.
            TextFragmentAbsorber absorber = new TextFragmentAbsorber
            {
                ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            };

            // Apply the absorber only to page 2 (Aspose.Pdf uses 1‑based indexing).
            doc.Pages[2].Accept(absorber);

            // If no fragments were found, just exit.
            if (absorber.TextFragments.Count == 0)
            {
                Console.WriteLine("No text fragments found on page 2.");
                return;
            }

            // Determine a baseline Y coordinate. The simplest heuristic is the average LLY of all fragments.
            double baselineY = absorber.TextFragments
                .Cast<TextFragment>()
                .Average(f => f.Rectangle.LLY);

            // Threshold (in points) to decide whether a fragment is superscript or subscript.
            const double offsetThreshold = 1.0; // tweak as needed for the specific PDF

            StringBuilder supersubTexts = new StringBuilder();

            foreach (TextFragment fragment in absorber.TextFragments)
            {
                double fragmentY = fragment.Rectangle.LLY;
                // Superscript: positioned noticeably above the baseline.
                // Subscript: positioned noticeably below the baseline.
                if (fragmentY > baselineY + offsetThreshold || fragmentY < baselineY - offsetThreshold)
                {
                    supersubTexts.AppendLine(fragment.Text);
                }
            }

            // Write the extracted text to a plain‑text file.
            File.WriteAllText(outputTxtPath, supersubTexts.ToString());

            Console.WriteLine($"Superscript/subscript text from page 2 saved to '{outputTxtPath}'.");
        }
    }
}
