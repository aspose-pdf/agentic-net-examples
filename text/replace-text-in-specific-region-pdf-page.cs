// Replace Text in a Specific Region of a PDF Page
//
// Demonstrates loading a PDF, searching for the word "Draft" within a defined rectangle on page 2,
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
            // TextSearchOptions now requires a constructor argument (e.g., searchInAnnotations).
            // The boolean "true" enables searching in annotations; adjust as needed.
            TextSearchOptions searchOptions = new TextSearchOptions(true)
            {
                Rectangle = new Rectangle(100, 500, 400, 600)
            };

            // Create an absorber that looks for the word "Draft" within the specified region
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Draft", searchOptions);

            // Apply the absorber only to page 2 (pages are 1‑based)
            doc.Pages[2].Accept(absorber);

            // Replace each found occurrence with the desired text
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
