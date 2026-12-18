// Add StrikeOut Annotation to a Specific Word in PDF
//
// Shows how to locate a target word with TextFragmentAbsorber, create a red strike‑out annotation
// over its rectangle, and save the modified PDF.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output_strikeout.pdf";
        const string targetWord = "Aspose";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Search for the target word and obtain its fragments (positions)
                TextFragmentAbsorber absorber = new TextFragmentAbsorber(targetWord);
                doc.Pages.Accept(absorber);

                // Iterate over all found fragments
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    // The fragment provides the Page object directly
                    Page page = fragment.Page;

                    // Rectangle of the fragment (coordinates are in PDF user space)
                    Aspose.Pdf.Rectangle rect = fragment.Rectangle;

                    // Create a strike‑out annotation over the fragment rectangle
                    StrikeOutAnnotation strike = new StrikeOutAnnotation(page, rect)
                    {
                        Color = Aspose.Pdf.Color.Red,
                        Flags = AnnotationFlags.Print
                    };

                    // Add the annotation to the page
                    page.Annotations.Add(strike);
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Strike‑out annotation added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
