// Replace Text Within a Rectangle on a PDF Page
//
// Demonstrates loading a PDF, searching for the word "Draft" inside a specific rectangle on page 4,
// replacing it with "Final", and saving the updated document.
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
            // Define the rectangle (llx, lly, urx, ury) where the replacement should occur
            Rectangle targetRect = new Rectangle(50, 50, 300, 300);

            // Create a TextFragmentAbsorber that searches for the word "Draft"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Draft");

            // Configure search options: limit the search to the defined rectangle
            absorber.TextSearchOptions = new TextSearchOptions(true)
            {
                Rectangle = targetRect
            };

            // Apply the absorber to page 4 (pages are 1‑based in Aspose.Pdf)
            doc.Pages[4].Accept(absorber);

            // Replace each found fragment with the new text
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = "Final";
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
