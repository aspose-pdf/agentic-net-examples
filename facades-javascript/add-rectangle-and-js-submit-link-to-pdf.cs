// Add JavaScript Submit Link and Visual Rectangle to PDF Page
//
// Demonstrates loading a PDF, drawing a visual rectangle on page two using a Graph object, and
// overlaying a JavaScript link annotation that submits form data to a URL.
//
// Aspose.PDF for .NET 26.12.0 example (Facades javascript), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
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

        // Load the PDF document.
        Document doc = new Document(inputPath);

        // Ensure the document has at least two pages.
        if (doc.Pages.Count < 2)
        {
            Console.Error.WriteLine("The PDF does not contain a page 2.");
            return;
        }

        // Work with page 2.
        Page page = doc.Pages[2];

        // Annotation rectangle (lower‑left x,y, upper‑right x,y).
        Aspose.Pdf.Rectangle annRect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

        // ------------------------------------------------------------
        // 1. Draw a visual rectangle on the page using a Graph object.
        // ------------------------------------------------------------
        // Graph size must match the page size.
        Graph graph = new Graph(page.PageInfo.Width, page.PageInfo.Height);

        // Graph drawing rectangle uses (left, bottom, width, height).
        float left   = (float)annRect.LLX;
        float bottom = (float)annRect.LLY;
        float width  = (float)(annRect.URX - annRect.LLX);
        float height = (float)(annRect.URY - annRect.LLY);

        Aspose.Pdf.Drawing.Rectangle shape = new Aspose.Pdf.Drawing.Rectangle(left, bottom, width, height);
        shape.GraphInfo.Color = Aspose.Pdf.Color.Black;          // border colour
        shape.GraphInfo.LineWidth = 2f;                         // border thickness
        shape.GraphInfo.FillColor = Aspose.Pdf.Color.LightGray; // fill colour
        graph.Shapes.Add(shape);
        page.Paragraphs.Add(graph);

        // ------------------------------------------------------------
        // 2. Add a JavaScript link annotation over the same rectangle.
        // ------------------------------------------------------------
        LinkAnnotation link = new LinkAnnotation(page, annRect)
        {
            Action = new JavascriptAction("this.submitForm({cURL:'https://example.com/submit'});")
        };
        // Optional visual border for the link.
        link.Color = Aspose.Pdf.Color.Black;
        page.Annotations.Add(link);

        // Save the modified PDF.
        doc.Save(outputPath);
        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
