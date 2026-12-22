// Load PDF, use TextFragmentAbsorber to reduce each fragment's FontSize by 5% on page 13, extract
// adjusted text, and write to output.txt.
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
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 13 pages (Aspose.Pdf uses 1‑based indexing).
            if (doc.Pages.Count < 13)
            {
                Console.Error.WriteLine("The document does not contain page 13.");
                return;
            }

            // Target page 13.
            Page page13 = doc.Pages[13];

            // Absorb text fragments from the page.
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            page13.Accept(absorber);

            // Reduce each fragment's font size by 5 %.
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Use a float literal (0.95f) to avoid double‑to‑float implicit conversion.
                fragment.TextState.FontSize = fragment.TextState.FontSize * 0.95f;
            }

            // Build the adjusted text output.
            var sb = new System.Text.StringBuilder();
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                sb.AppendLine(fragment.Text);
            }

            // Write the result to a text file.
            File.WriteAllText(outputTxtPath, sb.ToString());
        }

        Console.WriteLine($"Adjusted text from page 13 written to '{outputTxtPath}'.");
    }
}
