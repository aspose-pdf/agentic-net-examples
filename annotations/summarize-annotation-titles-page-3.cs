// Summarize Annotation Titles on Page Three
//
// The example extracts the Title property from all TextAnnotation objects on page three of a PDF,
// concatenates them, and adds the result as a FreeTextAnnotation summary on the same page.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Drawing; // for System.Drawing.Color used in DefaultAppearance
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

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
            // Page indexing in Aspose.Pdf is 1‑based
            const int targetPageNumber = 3;
            if (doc.Pages.Count < targetPageNumber)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages.");
                return;
            }

            Page pageThree = doc.Pages[targetPageNumber];

            // Collect titles from all TextAnnotation objects on page three
            StringBuilder titlesBuilder = new StringBuilder();
            foreach (Annotation annotation in pageThree.Annotations)
            {
                if (annotation is TextAnnotation textAnno)
                {
                    // Title may be null; skip empty titles
                    if (!string.IsNullOrEmpty(textAnno.Title))
                    {
                        titlesBuilder.AppendLine(textAnno.Title);
                    }
                }
            }

            // Prepare the summary text
            string summaryText = titlesBuilder.Length > 0
                ? titlesBuilder.ToString().TrimEnd()
                : "No annotation titles found on page 3.";

            // Define a rectangle for the FreeTextAnnotation (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(50, 700, 550, 800);

            // Build the required DefaultAppearance (font name, size, System.Drawing.Color)
            DefaultAppearance appearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);

            // Create the FreeTextAnnotation with the correct constructor
            FreeTextAnnotation summaryAnno = new FreeTextAnnotation(pageThree, rect, appearance)
            {
                Contents = summaryText,
                // Background colour is the inherited Color property
                Color = Aspose.Pdf.Color.LightGray,
                // Make the annotation visible when the document is opened
                Flags = AnnotationFlags.Print
            };

            // Set the border – Border requires the parent annotation in its ctor and has no Color property
            summaryAnno.Border = new Border(summaryAnno) { Width = 1 };

            // Add the new annotation to page three
            pageThree.Annotations.Add(summaryAnno);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotations summary saved to '{outputPath}'.");
    }
}
