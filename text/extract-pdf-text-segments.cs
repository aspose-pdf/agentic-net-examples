// Extract PDF Text Segments with Positions
//
// Loads a PDF, extracts each text segment's content and its coordinates using Aspose.Pdf's
// TextFragmentAbsorber, and writes the segment information to a text file.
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
        const string pdfPath = "input.pdf";
        const string outputPath = "segments.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Use TextFragmentAbsorber to get access to TextFragments collection
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
            doc.Pages.Accept(absorber);

            // Open the output file for writing
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // Iterate over each TextFragment
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    // Page number is obtained from the Page object
                    int pageNumber = fragment.Page.Number;

                    // Each fragment may contain multiple segments (e.g., different fonts or positions)
                    foreach (TextSegment segment in fragment.Segments)
                    {
                        // Use the segment's rectangle to obtain coordinates (LLX, LLY)
                        var rect = segment.Rectangle;
                        string line = $"Page {pageNumber}, Segment Text: \"{segment.Text}\", X={rect.LLX}, Y={rect.LLY}";
                        writer.WriteLine(line);
                    }
                }
            }
        }

        Console.WriteLine($"Segment information saved to '{outputPath}'.");
    }
}
