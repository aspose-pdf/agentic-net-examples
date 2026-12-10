// Replace 'Small' and Expand Font to Fill Rectangle in PDF
//
// Loads a PDF, finds every occurrence of the word "Small", removes it, and inserts a new text
// fragment positioned inside a defined rectangle with a larger font size to fill the area, then
// saves the modified PDF.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Search for all occurrences of the word "Small" in the whole document
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Small");
            doc.Pages.Accept(absorber);

            // Define the target rectangle (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle targetRect = new Aspose.Pdf.Rectangle(250, 250, 550, 350);

            // Replace each found fragment by removing the original and inserting a new one at the desired location
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // The fragment knows on which page it resides via the Page property
                int pageNumber = fragment.Page.Number; // correct way to get page number
                Page page = doc.Pages[pageNumber];

                // Remove the original fragment from the page
                page.Paragraphs.Remove(fragment);

                // Create a new fragment with the same text (or any replacement you need)
                TextFragment newFragment = new TextFragment(fragment.Text);
                // Position sets the lower‑left corner; the rectangle defines the bounding box for visual reference only
                newFragment.Position = new Position(targetRect.LLX, targetRect.LLY);
                // The Rectangle property of TextFragment is read‑only, so we do NOT assign it.
                // Instead we rely on Position and a sufficiently large FontSize to fill the area.
                newFragment.TextState.FontSize = 72; // Expand font size to fill the rectangle

                // Add the new fragment to the same page
                page.Paragraphs.Add(newFragment);
            }

            // Save the modified PDF (default PDF format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
