// Add Link Annotations to Search Term in PDF
//
// Loads a PDF, searches for the phrase "Summary", draws a visible rectangle around each occurrence
// and attaches a web link annotation, then saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string searchTerm = "Summary";
        const string linkUrl = "https://example.com";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Search for all occurrences of the phrase "Summary"
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(searchTerm);
            // Optional: make the search case‑insensitive
            absorber.TextSearchOptions = new TextSearchOptions(true);
            doc.Pages.Accept(absorber);

            // Iterate over each found fragment
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Get the page that contains the fragment
                Page page = fragment.Page; // fragment.Page returns the Page object

                // Rectangle around the found text (Aspose.Pdf.Rectangle)
                Aspose.Pdf.Rectangle rect = fragment.Rectangle;

                // Create a link annotation that also serves as a visible rectangle
                LinkAnnotation link = new LinkAnnotation(page, rect)
                {
                    Action = new GoToURIAction(linkUrl)
                };
                // Border requires the parent annotation in its constructor
                link.Border = new Border(link) { Width = 1 };
                // Set the colour of the rectangle (border colour is set via the annotation's Color property)
                link.Color = Aspose.Pdf.Color.Blue;

                // Add the annotation to the page
                page.Annotations.Add(link);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
