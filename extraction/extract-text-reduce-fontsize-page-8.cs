// Extract Text from Page 8 and Reduce Font Size
//
// Loads a PDF, extracts text fragments from page 8 using TextFragmentAbsorber, reduces each
// fragment's font size by 30 %, and saves the resulting text to a file.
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
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("Document has fewer than 8 pages.");
                return;
            }

            // Use TextFragmentAbsorber to access individual fragments.
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);

            // Extract fragments from page 8 only.
            doc.Pages[8].Accept(absorber);

            // Reduce each fragment's font size by 30% (multiply by 0.7f).
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.TextState.FontSize = fragment.TextState.FontSize * 0.7f; // FontSize is a float.
            }

            // Retrieve the combined text after the size adjustment.
            string extractedText = absorber.Text;

            File.WriteAllText(outputPath, extractedText);
        }

        Console.WriteLine($"Text extracted and saved to '{outputPath}'.");
    }
}
