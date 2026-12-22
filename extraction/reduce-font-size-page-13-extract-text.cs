// Load PDF, use TextFragmentAbsorber to reduce each fragment's FontSize by 15% on page 13, extract
// modified text, and write to output.txt.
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

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Verify the document has at least 13 pages (1‑based indexing)
                if (doc.Pages.Count < 13)
                {
                    Console.Error.WriteLine("Document contains fewer than 13 pages.");
                    return;
                }

                // Absorb text fragments from page 13 only
                TextFragmentAbsorber absorber = new TextFragmentAbsorber();
                doc.Pages[13].Accept(absorber);

                // Reduce each fragment's font size by 15%
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    if (fragment.TextState != null && fragment.TextState.FontSize > 0)
                    {
                        // FontSize is a float; use a float literal to avoid CS0266
                        fragment.TextState.FontSize *= 0.85f; // 15% reduction
                    }
                }

                // Collect the modified text
                using (StringWriter writer = new StringWriter())
                {
                    foreach (TextFragment fragment in absorber.TextFragments)
                    {
                        writer.Write(fragment.Text);
                    }

                    // Write the result to a text file
                    File.WriteAllText(outputPath, writer.ToString());
                }

                Console.WriteLine($"Modified text saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
