// Add Link and Text Annotations to a PDF and Retrieve the Link URI
//
// The example loads an existing PDF, adds a clickable link annotation and a text note annotation,
// iterates the page annotations to read the link's URL, and saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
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
            // Ensure the document has at least one page
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            // Page indexing in Aspose.Pdf is 1‑based
            Page page = doc.Pages[1];

            // ---------- Add a Link Annotation ----------
            // Define the rectangle (llx, lly, urx, ury) in points
            Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 700, 300, 750);

            // Create a link that points to an external URL
            LinkAnnotation link = new LinkAnnotation(page, linkRect);
            link.Action = new GoToURIAction("https://example.com");
            // LinkAnnotation has no Title property; use Contents for visible text if needed
            link.Contents = "Example Link";
            link.Border = new Border(link) { Width = 1 };
            page.Annotations.Add(link);

            // ---------- Add an extra Text Annotation ----------
            Aspose.Pdf.Rectangle textRect = new Aspose.Pdf.Rectangle(100, 600, 300, 650);
            TextAnnotation textAnn = new TextAnnotation(page, textRect);
            textAnn.Title    = "Note";
            textAnn.Contents = "This is a text annotation.";
            textAnn.Open     = true;
            textAnn.Icon     = TextIcon.Note;
            page.Annotations.Add(textAnn);

            // ---------- Retrieve contents of the Link Annotation ----------
            foreach (Annotation ann in page.Annotations)
            {
                if (ann is LinkAnnotation linkAnn && linkAnn.Action is GoToURIAction uriAct)
                {
                    Console.WriteLine($"Link annotation URI: {uriAct.URI}");
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
