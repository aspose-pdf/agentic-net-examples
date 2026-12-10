// Create PDF with Graph and Maroon Dashed Line
//
// The example creates a PDF document, adds a 450×250 graph, draws a maroon line with a dash phase
// of 6 inside the graph, and saves the file as MaroonDashPhase6Line.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // -------------------------------------------------
            // Add a simple graph (450 × 250 points) using Graph
            // -------------------------------------------------
            // Graph constructor now uses double parameters.
            Graph graph = new Graph(450.0, 250.0)
            {
                Left = 50,               // distance from the left edge of the page
                Top = 500,               // distance from the top edge of the page
                Title = new TextFragment("Sample Graph")
            };

            // Optional: draw a border rectangle to visualise the graph area
            Aspose.Pdf.Drawing.Rectangle border = new Aspose.Pdf.Drawing.Rectangle(0, 0, 450, 250);
            border.GraphInfo.Color = Color.Black;
            border.GraphInfo.LineWidth = 1;
            graph.Shapes.Add(border);

            // -------------------------------------------------
            // Add a maroon line with dash phase 6 inside the same graph
            // -------------------------------------------------
            // Line constructor expects an array: {x1, y1, x2, y2}
            Line maroonLine = new Line(new float[] { 0, 125, 450, 125 }); // horizontal line across the middle
            maroonLine.GraphInfo.Color = Color.FromRgb(0.5, 0, 0); // maroon (50% red)
            maroonLine.GraphInfo.LineWidth = 1;
            maroonLine.GraphInfo.DashArray = new int[] { 6, 6 }; // 6 units on, 6 units off
            maroonLine.GraphInfo.DashPhase = 6;                // dash offset
            graph.Shapes.Add(maroonLine);

            // Add the graph (which now contains the line) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save("MaroonDashPhase6Line.pdf");
        }

        Console.WriteLine("PDF created: MaroonDashPhase6Line.pdf");
    }
}