// Reduce Font Size on Page 15 and Extract Text
//
// Loads a PDF, uses TextFragmentAbsorber to access text fragments on page 15, reduces each
// fragment's font size by 10%, and writes the modified text to a plain‑text file.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify that page 15 exists (pages are 1‑based)
            if (doc.Pages.Count < 15)
            {
                Console.Error.WriteLine("The document has fewer than 15 pages.");
                return;
            }

            // Absorb text fragments from page 15
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages[15].Accept(absorber);

            // Reduce each fragment's font size by 10%
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                if (fragment.TextState != null && fragment.TextState.FontSize > 0)
                {
                    // FontSize is a float; use a float literal or cast the result
                    fragment.TextState.FontSize = (float)(fragment.TextState.FontSize * 0.9);
                    // alternatively: fragment.TextState.FontSize *= 0.9f;
                }
            }

            // Get the modified text
            string modifiedText = absorber.Text;

            // Write the text to a plain‑text file
            File.WriteAllText(outputPath, modifiedText);
        }

        Console.WriteLine($"Modified text saved to '{outputPath}'.");
    }
}
