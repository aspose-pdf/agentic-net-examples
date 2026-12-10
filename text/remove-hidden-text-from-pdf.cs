// Remove Hidden Text from PDF using TextFragmentAbsorber
//
// Loads a PDF, uses TextFragmentAbsorber to locate text fragments with zero or negative font size
// (hidden text), clears their content, and saves the cleaned document.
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
            // Absorb all text fragments in the document
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages.Accept(absorber);

            // Iterate over each fragment and clear those that are hidden (zero/negative font size)
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                if (fragment.TextState.FontSize <= 0)
                {
                    // Removing the fragment's text effectively deletes the hidden content
                    fragment.Text = string.Empty;
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Hidden text removed. Saved to '{outputPath}'.");
    }
}
