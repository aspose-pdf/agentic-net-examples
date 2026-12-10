// Replace 'Confidential' with 'Public' Using Page-Bound Search
//
// Loads a PDF, searches for the phrase "Confidential" limited to page bounds using
// TextSearchOptions, replaces each occurrence with "Public", and saves the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // TextSearchOptions now requires a constructor argument (searchInAnnotations).
            // After construction we can still set other properties such as LimitToPageBounds.
            TextSearchOptions searchOptions = new TextSearchOptions(false)
            {
                LimitToPageBounds = true
            };

            // Create an absorber that searches for the exact phrase "Confidential"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber("Confidential", searchOptions);

            // Apply the absorber to all pages of the document
            doc.Pages.Accept(absorber);

            // Replace each found occurrence with the desired text
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                fragment.Text = "Public";
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Replacement completed. Saved to '{outputPath}'.");
    }
}
