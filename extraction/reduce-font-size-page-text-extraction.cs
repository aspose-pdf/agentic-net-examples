// Reduce Font Size of Text Fragments on Page 14 and Extract Text
//
// Loads a PDF, captures text fragments on page 14 with TextFragmentAbsorber, reduces each
// fragment's font size by 12%, and writes the combined modified text to a plain‑text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 14 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 14)
            {
                Console.Error.WriteLine("The document contains fewer than 14 pages.");
                return;
            }

            // Capture text fragments on page 14
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages[14].Accept(absorber);

            // Reduce each fragment's font size by 12% (use float literal to match FontSize type)
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.TextState.FontSize = fragment.TextState.FontSize * 0.88f;
            }

            // Concatenate the (now modified) fragment texts
            StringBuilder sb = new StringBuilder();
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                sb.Append(fragment.Text);
            }

            // Write the resulting text to a plain‑text file
            File.WriteAllText(outputPath, sb.ToString());
        }

        Console.WriteLine($"Modified text saved to '{outputPath}'.");
    }
}