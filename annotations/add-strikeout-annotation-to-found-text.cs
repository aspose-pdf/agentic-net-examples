// Add Strike‑Out Annotation to Found Text in PDF
//
// The example searches for a specific phrase in a PDF using TextFragmentAbsorber, then creates a
// red semi‑transparent strike‑out annotation at the location of the first occurrence and saves the
// modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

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
        const string outputPath = "output_strikeout.pdf";
        const string searchText = "target phrase";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Search for the text using TextFragmentAbsorber (gives access to TextFragments)
                TextFragmentAbsorber absorber = new TextFragmentAbsorber(searchText);
                absorber.TextSearchOptions = new TextSearchOptions(true); // case‑insensitive
                doc.Pages.Accept(absorber);

                // If no fragments were found, exit
                if (absorber.TextFragments.Count == 0)
                {
                    Console.WriteLine("Text not found.");
                    doc.Save(outputPath); // save unchanged PDF
                    return;
                }

                // Use the first occurrence's rectangle for the annotation (0‑based indexing)
                TextFragment fragment = absorber.TextFragments[0];
                Aspose.Pdf.Rectangle rect = fragment.Rectangle;

                // The fragment knows the page it belongs to
                Page page = fragment.Page;

                // Create a strike‑out annotation on that page
                StrikeOutAnnotation strike = new StrikeOutAnnotation(page, rect)
                {
                    Color = Aspose.Pdf.Color.Red,
                    Opacity = 0.5
                };

                // Add the annotation to the page
                page.Annotations.Add(strike);

                // Save the modified PDF
                doc.Save(outputPath);
                Console.WriteLine($"Strike‑out annotation added and saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
