// Replace Placeholder Text and Move to New Rectangle in PDF
//
// The example loads a PDF, finds all occurrences of a placeholder string, replaces the text, and
// repositions the new text within a specified rectangle before saving the document.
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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Find all occurrences of the placeholder text
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("LongPlaceholder");
            doc.Pages.Accept(absorber);

            // Define the new rectangle where the replacement text will be placed
            Rectangle newRect = new Rectangle(100, 100, 400, 200);

            // Replace each found fragment with the new text and move it to the new rectangle
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = "ReplacedText";
                // Position the fragment at the lower‑left corner of the rectangle
                fragment.Position = new Position(newRect.LLX, newRect.LLY);
                // Optionally set the rectangle explicitly (some versions expose this property)
                // If the property is not available, the Position alone is sufficient for placement.
                // fragment.Rectangle = newRect; // Uncomment if Rectangle property exists
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
