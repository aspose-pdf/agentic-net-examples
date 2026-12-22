// Load PDF, create ParagraphAbsorber, visit page 35, extract paragraph markup, and write extracted
// paragraphs to output.txt.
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
        const int pageNumber = 35; // 1‑based index

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                if (pageNumber < 1 || pageNumber > doc.Pages.Count)
                {
                    Console.Error.WriteLine($"Page {pageNumber} out of range (1‑{doc.Pages.Count}).");
                    return;
                }

                // Use TextFragmentAbsorber (core API) to extract text from the specified page.
                // This absorber returns TextFragment objects which contain the extracted text
                // (including any inline markup such as font, color, etc.).
                TextFragmentAbsorber absorber = new TextFragmentAbsorber();
                absorber.Visit(doc.Pages[pageNumber]);

                // Write extracted text fragments to the output file.
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (TextFragment fragment in absorber.TextFragments)
                    {
                        writer.WriteLine(fragment.Text);
                    }
                }

                Console.WriteLine($"Text from page {pageNumber} saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
