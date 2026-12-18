// Add Summary FreeTextAnnotation to PDF Page
//
// The example reads markup annotations on page 2, extracts their Subject values, creates a
// FreeTextAnnotation summarizing those subjects, adds it to the page, and saves the modified PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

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
            // Page indexing in Aspose.Pdf is 1‑based; page 2 is the target
            Page page = doc.Pages[2];

            // Collect the Subject of each existing markup annotation on page 2
            StringBuilder subjects = new StringBuilder();
            foreach (Annotation ann in page.Annotations)
            {
                if (ann is MarkupAnnotation markup && !string.IsNullOrEmpty(markup.Subject))
                {
                    if (subjects.Length > 0) subjects.Append("; ");
                    subjects.Append(markup.Subject);
                }
            }

            // Prepare the summary text for the FreeTextAnnotation
            string summary = subjects.Length > 0
                ? $"Annotations subjects: {subjects}"
                : "No annotations on page 2.";

            // Define a rectangle for the FreeTextAnnotation (llx, lly, urx, ury)
            // Adjust coordinates as needed; here we place it near the top‑left corner
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(50, 750, 550, 800);

            // FreeTextAnnotation requires a DefaultAppearance (font, size, color)
            var appearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);
            FreeTextAnnotation freeText = new FreeTextAnnotation(page, rect, appearance)
            {
                Contents = summary,
                Title    = "Summary",
                Color    = Aspose.Pdf.Color.LightYellow // background colour
            };

            // Add the new annotation to the page
            page.Annotations.Add(freeText);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
