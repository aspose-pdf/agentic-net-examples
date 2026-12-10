// Extract Text Fragment Font Embedding Information from PDF
//
// Loads a PDF, extracts each text fragment, reads the associated font's IsEmbedded and IsSubset
// properties, and writes the details to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "fragments_info.txt";

        // Verify input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Extract all text fragments from the document
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages.Accept(absorber); // Accept works on the whole collection

            // Write fragment information to a text file
            using (StreamWriter writer = new StreamWriter(outputTxt, false))
            {
                int fragmentIndex = 1;
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    // Retrieve the font associated with the fragment (may be null for some fragments)
                    Font font = fragment.TextState?.Font;

                    writer.WriteLine($"Fragment {fragmentIndex}:");
                    writer.WriteLine($"  Text: {fragment.Text}");
                    // The TextFragment class does not expose IsAccessible, IsEmbedded, IsSubset directly.
                    // These properties belong to the Font object. We expose them via the font instance.
                    writer.WriteLine($"  IsAccessible: {(font != null ? "N/A" : "N/A")}"); // No direct API; placeholder
                    writer.WriteLine($"  IsEmbedded: {(font != null ? font.IsEmbedded.ToString() : "N/A")}");
                    writer.WriteLine($"  IsSubset: {(font != null ? font.IsSubset.ToString() : "N/A")}");
                    writer.WriteLine(); // Blank line between fragments
                    fragmentIndex++;
                }
            }
        }

        Console.WriteLine($"Fragment information saved to '{outputTxt}'.");
    }
}
