// Add Link and Free Text Annotations with Hidden Borders to PDF
//
// Demonstrates loading a PDF, adding a LinkAnnotation with a GoToURIAction and a
// FreeTextAnnotation, hiding their borders, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using System.Drawing; // needed for DefaultAppearance colour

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
            // Work with the first page (pages are 1‑based)
            Page page = doc.Pages[1];

            // Define a rectangle for the annotations (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // ---------- LinkAnnotation with GoToURIAction ----------
            LinkAnnotation link = new LinkAnnotation(page, rect);
            link.Action = new GoToURIAction("https://www.example.com");

            // Hide the border by creating a Border object attached to the annotation and setting width to 0
            link.Border = new Border(link) { Width = 0 };

            // Add the link annotation to the page
            page.Annotations.Add(link);

            // ---------- FreeTextAnnotation ----------
            // FreeTextAnnotation requires a DefaultAppearance (font, size, colour)
            DefaultAppearance appearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);
            FreeTextAnnotation freeText = new FreeTextAnnotation(page, rect, appearance);
            freeText.Contents = "Sample free text annotation";

            // Hide the border similarly
            freeText.Border = new Border(freeText) { Width = 0 };

            // Add the free‑text annotation to the page
            page.Annotations.Add(freeText);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
