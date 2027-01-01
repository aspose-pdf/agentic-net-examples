// Draw Polygon and Add JavaScript Link to PDF
//
// Loads a PDF, draws a filled triangle using Aspose.Pdf's Graph and Line objects, attaches a
// clickable link annotation that runs JavaScript to set a variable, and saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades javascript), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;          // Graph, Line, etc.
using Aspose.Pdf.Annotations;      // LinkAnnotation, JavascriptAction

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

        // Load the PDF document
        Document doc = new Document(inputPath);
        Page page = doc.Pages[1]; // work on the first page

        // ------------------------------------------------------------
        // 1. Draw a filled polygon (triangle) using a Graph container
        // ------------------------------------------------------------
        // Create a Graph that covers the whole page
        Graph graph = new Graph(page.PageInfo.Width, page.PageInfo.Height);

        // Define the polygon points (closed shape). The last point repeats the first to close it.
        float[] polygonPoints = new float[]
        {
            100f, 500f,   // point 1
            200f, 500f,   // point 2
            150f, 600f,   // point 3
            100f, 500f    // back to point 1 to close the shape
        };

        // In Aspose.Pdf a polygon is represented by a Line shape with a FillColor.
        Line polygon = new Line(polygonPoints);
        polygon.GraphInfo.FillColor = Color.Yellow;   // interior fill
        polygon.GraphInfo.Color = Color.Black;        // stroke color
        polygon.GraphInfo.LineWidth = 2f;              // stroke width

        // Add the polygon to the graph and the graph to the page
        graph.Shapes.Add(polygon);
        page.Paragraphs.Add(graph);

        // ------------------------------------------------------------
        // 2. Attach a JavaScript link that sets a variable
        // ------------------------------------------------------------
        string javaScript = "var myVar = 'Hello from JavaScript';";

        // Define the clickable rectangle (lower‑left x,y, upper‑right x,y)
        Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 500, 200, 550);

        // Create a link annotation and assign a JavascriptAction
        LinkAnnotation link = new LinkAnnotation(page, linkRect)
        {
            Action = new JavascriptAction(javaScript)
        };
        page.Annotations.Add(link);

        // ------------------------------------------------------------
        // 3. Save the modified PDF
        // ------------------------------------------------------------
        doc.Save(outputPath);
        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
