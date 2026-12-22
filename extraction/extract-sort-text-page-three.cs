// Load the PDF, extract text from page three, sort fragments by X coordinate, and write to txt
// file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "page3_text.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least three pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            // Extract text fragments from page 3 (Aspose.Pdf uses 1‑based indexing)
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();

            // Apply the absorber to the specific page
            doc.Pages[3].Accept(absorber);

            // Get the collection of extracted fragments
            TextFragmentCollection fragments = absorber.TextFragments;

            // Sort fragments by their X coordinate (left‑most position)
            List<TextFragment> sortedFragments = fragments
                .OrderBy(f => f.Position.XIndent) // XIndent is the left X coordinate of the fragment
                .ToList();

            // Write the sorted text to a plain‑text file
            using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
            {
                foreach (TextFragment fragment in sortedFragments)
                {
                    // Write each fragment's text followed by a space to preserve separation
                    writer.Write(fragment.Text + " ");
                }
            }

            Console.WriteLine($"Extracted and sorted text from page 3 saved to '{outputTxtPath}'.");
        }
    }
}