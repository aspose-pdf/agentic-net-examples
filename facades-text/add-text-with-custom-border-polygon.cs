// Add Text with Custom Border Polygon to PDF
//
// Shows how to load a PDF, place a TextFragment at a given position, draw a red rectangular border
// polygon around the text using Graph and Line, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;          // Graph, Line, etc.
using Aspose.Pdf.Text;             // TextFragment, FontRepository

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string text       = "Sample Text";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document pdf = new Document(inputPath);
        Page page = pdf.Pages[1]; // pages are 1‑based

        // Text appearance settings
        float textX = 100f; // lower‑left X coordinate
        float textY = 500f; // lower‑left Y coordinate

        // Add the text using a TextFragment
        TextFragment tf = new TextFragment(text);
        tf.Position = new Position(textX, textY);
        tf.TextState.Font = FontRepository.FindFont("Arial");
        tf.TextState.FontSize = 12;
        tf.TextState.ForegroundColor = Aspose.Pdf.Color.Black;
        page.Paragraphs.Add(tf);

        // Approximate text dimensions (width = 100, height = 15) for the border
        float padding = 5f;
        float rectX1 = textX - padding;
        float rectY1 = textY - padding;
        float rectX2 = textX + 100f + padding;
        float rectY2 = textY + 15f + padding;

        // Create a Graph container that covers the whole page
        Graph graph = new Graph(page.PageInfo.Width, page.PageInfo.Height);

        // Build a closed poly‑line (polygon) that represents the border
        // The point list must return to the start point to close the shape.
        Line polygon = new Line(new float[]
        {
            rectX1, rectY1,
            rectX2, rectY1,
            rectX2, rectY2,
            rectX1, rectY2,
            rectX1, rectY1 // close the polygon
        });
        polygon.GraphInfo.Color = Aspose.Pdf.Color.Red;   // stroke colour
        polygon.GraphInfo.LineWidth = 2f;                 // stroke width
        // No fill colour is needed for a simple border
        graph.Shapes.Add(polygon);

        // Add the graph (which now contains the polygon) to the page
        page.Paragraphs.Add(graph);

        // Save the modified PDF
        pdf.Save(outputPath);

        Console.WriteLine($"PDF saved with text and border to '{outputPath}'.");
    }
}
