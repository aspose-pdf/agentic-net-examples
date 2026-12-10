// Add Multiple Link Annotations with Different Borders to a PDF Page
//
// Demonstrates how to add several LinkAnnotation objects with distinct border styles and colors to
// the second page of a PDF and then save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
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

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document has fewer than 2 pages.");
                return;
            }

            Page page = doc.Pages[2];

            // ---------- First LinkAnnotation ----------
            var rect1 = new Rectangle(100, 500, 200, 550);
            var link1 = new LinkAnnotation(page, rect1)
            {
                Action = new GoToURIAction("https://example.com")
            };
            // Border requires the annotation as its parent
            link1.Border = new Border(link1) { Width = 2, Style = BorderStyle.Solid };
            // Border colour is set via the annotation's Color property
            link1.Color = Color.FromRgb(1, 0, 0); // Red
            page.Annotations.Add(link1);

            // ---------- Second LinkAnnotation ----------
            var rect2 = new Rectangle(250, 500, 350, 550);
            var link2 = new LinkAnnotation(page, rect2)
            {
                Action = new GoToURIAction("https://aspose.com")
            };
            link2.Border = new Border(link2) { Width = 1, Style = BorderStyle.Dashed };
            link2.Color = Color.FromRgb(0, 0, 1); // Blue
            page.Annotations.Add(link2);

            // ---------- Third LinkAnnotation ----------
            var rect3 = new Rectangle(400, 500, 500, 550);
            var link3 = new LinkAnnotation(page, rect3)
            {
                Action = new GoToURIAction("https://github.com")
            };
            link3.Border = new Border(link3) { Width = 3, Style = BorderStyle.Beveled };
            link3.Color = Color.FromRgb(0, 1, 0); // Green
            page.Annotations.Add(link3);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}