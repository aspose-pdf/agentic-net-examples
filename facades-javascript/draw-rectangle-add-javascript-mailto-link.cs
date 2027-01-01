// Draw Shape and Add JavaScript Mailto Link to PDF
//
// Loads a PDF, draws a red rectangle on the first page using a Graph, adds a JavaScript link that
// opens a mailto URL when clicked, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades javascript), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // contains JavascriptAction, LinkAnnotation, etc.
using Aspose.Pdf.Drawing;   // Graph, Rectangle, Color, etc.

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

        // Load the PDF.
        var doc = new Document(inputPath);
        Page page = doc.Pages[1]; // work with the first page

        // ------------------------------------------------------------
        // 1. Draw a red rectangle shape on the page using a Graph.
        // ------------------------------------------------------------
        var graph = new Graph(page.PageInfo.Width, page.PageInfo.Height);
        var drawRect = new Aspose.Pdf.Drawing.Rectangle(100f, 500f, 200f, 50f);
        drawRect.GraphInfo.Color = Color.Red;                 // border color
        drawRect.GraphInfo.LineWidth = 1f;                    // border thickness
        drawRect.GraphInfo.FillColor = Color.Transparent;    // transparent fill
        graph.Shapes.Add(drawRect);
        page.Paragraphs.Add(graph);

        // ------------------------------------------------------------
        // 2. Add a JavaScript link that opens a mailto URL when clicked.
        // ------------------------------------------------------------
        var linkRect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);
        string javaScript = "app.launchURL('mailto:someone@example.com');";
        var link = new LinkAnnotation(page, linkRect)
        {
            Action = new JavascriptAction(javaScript) // correct class name (lower‑case 's')
        };
        link.Color = Color.Red; // optional visible border
        page.Annotations.Add(link);

        // ------------------------------------------------------------
        // 3. Save the modified PDF.
        // ------------------------------------------------------------
        doc.Save(outputPath);
        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
