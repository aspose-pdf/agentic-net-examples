// Add FreeText Annotation Using TextFragmentAbsorber
//
// Shows how to locate specific text in a PDF with TextFragmentAbsorber, create a FreeTextAnnotation
// at the found coordinates, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color used in DefaultAppearance
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string searchText = "Sample";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Locate the desired text fragments
            TextFragmentAbsorber absorber = new TextFragmentAbsorber(searchText);
            doc.Pages.Accept(absorber);

            // DefaultAppearance is mandatory for FreeTextAnnotation
            DefaultAppearance appearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);

            foreach (TextFragment fragment in absorber.TextFragments)
            {
                // Bounding rectangle of the found fragment
                Aspose.Pdf.Rectangle rect = fragment.Rectangle;

                // Optional padding around the fragment
                double padding = 5;
                Aspose.Pdf.Rectangle annotationRect = new Aspose.Pdf.Rectangle(
                    rect.LLX - padding,
                    rect.LLY - padding,
                    rect.URX + padding,
                    rect.URY + padding);

                // Create the free‑text annotation on the page where the fragment was found
                FreeTextAnnotation freeText = new FreeTextAnnotation(
                    fragment.Page,
                    annotationRect,
                    appearance)
                {
                    Contents = "Annotation added by TextFragmentAbsorber",
                    Color = Aspose.Pdf.Color.Yellow // background / border colour
                };

                // Border requires the parent annotation in its constructor and has no Color property
                freeText.Border = new Border(freeText) { Width = 1 };

                // Add the annotation to the page's annotation collection
                fragment.Page.Annotations.Add(freeText);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with annotations to '{outputPath}'.");
    }
}
