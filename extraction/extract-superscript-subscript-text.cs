// Extract Superscript and Subscript Text from PDF Page 2
//
// Loads a PDF, identifies text fragments on page two that are likely superscript or subscript by
// comparing font sizes, and writes the extracted text to a plain‑text file.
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
        const string outputTxtPath = "superscript_subscript_page2.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure we are accessing the correct page (1‑based indexing).
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document has fewer than 2 pages.");
                return;
            }

            // Use TextFragmentAbsorber (not TextAbsorber) to get access to TextFragments.
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

            // Extract text only from page 2.
            Page page = doc.Pages[2];
            page.Accept(absorber);

            // If there are no fragments, just write an empty file.
            if (absorber.TextFragments.Count == 0)
            {
                File.WriteAllText(outputTxtPath, string.Empty);
                Console.WriteLine($"No text found on page 2. Empty file created at '{outputTxtPath}'.");
                return;
            }

            // Determine an average font size for the page – this helps us decide what is "small" enough to be superscript/subscript.
            double avgFontSize = absorber.TextFragments.Average(f => f.TextState.FontSize);
            // A simple threshold: fragments whose font size is less than 80% of the average are considered superscript/subscript.
            const double sizeThresholdFactor = 0.8;

            // Build the result string containing only superscript or subscript fragments.
            StringWriter resultWriter = new StringWriter();

            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Aspose.Pdf does not expose IsSuperscript / IsSubscript flags directly.
                // We approximate by checking the font size – smaller text is usually used for superscript/subscript.
                if (fragment.TextState.FontSize < avgFontSize * sizeThresholdFactor)
                {
                    resultWriter.WriteLine(fragment.Text);
                }
            }

            // Write the collected text to a plain‑text file.
            File.WriteAllText(outputTxtPath, resultWriter.ToString());

            Console.WriteLine($"Extracted superscript/subscript text saved to '{outputTxtPath}'.");
        } // Document is automatically closed and disposed here.
    }
}
