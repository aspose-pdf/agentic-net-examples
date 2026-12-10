// Add Free‑Text and Link Annotations with Hyperlink to PDF
//
// Demonstrates loading a PDF, placing a free‑text annotation and a clickable link annotation on the
// same rectangle, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string url = "https://example.com";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Work with the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Define the rectangle where the annotations will appear
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 300, 650);

            // ---------- Free‑text annotation ----------
            // FreeTextAnnotation requires a DefaultAppearance (font, size, color)
            DefaultAppearance ftAppearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Blue);
            FreeTextAnnotation freeText = new FreeTextAnnotation(page, rect, ftAppearance)
            {
                Contents = "Click the link below",
                // Optional background colour for the free‑text box
                Color = Aspose.Pdf.Color.LightGray
            };
            page.Annotations.Add(freeText);

            // ---------- Link annotation ----------
            LinkAnnotation link = new LinkAnnotation(page, rect)
            {
                Action = new GoToURIAction(url)
            };
            // Make the link border invisible (optional)
            link.Border = new Border(link) { Width = 0 };
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with free‑text and link annotations saved to '{outputPath}'.");
    }
}
