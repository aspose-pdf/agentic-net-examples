// Add Clickable Rectangle with JavaScript to PDF
//
// Loads a PDF, draws a rectangle on the first page, adds a JavaScript link that shows an alert when
// the rectangle is clicked, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades javascript), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string tempPath = "temp_with_rect.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1. Load the PDF and draw a rectangle on page 1 using the high‑level API.
        //    The drawing uses Aspose.Pdf.Drawing.Rectangle (different from the
        //    annotation rectangle type used by PdfContentEditor).
        // ---------------------------------------------------------------------
        using (var doc = new Document(inputPath))
        {
            // Get the first page.
            Page page = doc.Pages[1];

            // Create a Graph that covers the whole page.
            var graph = new Graph(page.PageInfo.Width, page.PageInfo.Height);

            // Rectangle coordinates: left = 100, bottom = 500, width = 200, height = 50
            var shapeRect = new Aspose.Pdf.Drawing.Rectangle(100f, 500f, 200f, 50f);
            shapeRect.GraphInfo.Color = Aspose.Pdf.Color.Black;                 // stroke colour
            shapeRect.GraphInfo.LineWidth = 2f;                                   // line width
            shapeRect.GraphInfo.FillColor = Aspose.Pdf.Color.Transparent;        // no fill

            // Add the rectangle shape to the graph and the graph to the page.
            graph.Shapes.Add(shapeRect);
            page.Paragraphs.Add(graph);

            // Save to a temporary file – this file will later be processed by
            // PdfContentEditor to add the JavaScript link.
            doc.Save(tempPath);
        }

        // ---------------------------------------------------------------------
        // 2. Use PdfContentEditor to add a JavaScript link over the same rectangle.
        //    PdfContentEditor works with System.Drawing types, so we must pass a
        //    System.Drawing.Rectangle and a System.Drawing.Color.
        // ---------------------------------------------------------------------
        var editor = new PdfContentEditor();
        editor.BindPdf(tempPath);

        // Annotation rectangle (x, y, width, height) – note the order is width/height,
        // not the upper‑right coordinates used by Aspose.Pdf.Rectangle.
        var linkRect = new System.Drawing.Rectangle(100, 500, 200, 50);
        string jsCode = "app.alert('Rectangle clicked!');";
        editor.CreateJavaScriptLink(jsCode, linkRect, 1, System.Drawing.Color.Transparent);

        editor.Save(outputPath);
        editor.Close();

        // Clean up the temporary file.
        if (File.Exists(tempPath)) File.Delete(tempPath);

        Console.WriteLine($"Rectangle with JavaScript link added and saved to '{outputPath}'.");
    }
}
