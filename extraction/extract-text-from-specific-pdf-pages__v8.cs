// Extract Text from Specific PDF Pages and Save to File
//
// Loads a PDF, extracts all text fragments from pages 23 and 24 using Aspose.Pdf's
// TextFragmentAbsorber, merges the content, and writes it to a plain‑text file.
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

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages we are interested in (1‑based indexing)
            int[] targetPages = new int[] { 23, 24 };

            StringBuilder sb = new StringBuilder();

            foreach (int pageNumber in targetPages)
            {
                // Guard against documents that have fewer pages than expected
                if (pageNumber < 1 || pageNumber > doc.Pages.Count)
                    continue;

                // Use TextFragmentAbsorber to collect all text fragments on the page
                TextFragmentAbsorber absorber = new TextFragmentAbsorber();
                doc.Pages[pageNumber].Accept(absorber);

                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    sb.AppendLine(fragment.Text);
                }
            }

            // Save the merged text to a plain‑text file
            File.WriteAllText(outputPath, sb.ToString());
        }

        Console.WriteLine($"Paragraphs from pages 23‑24 saved to '{outputPath}'.");
    }
}
