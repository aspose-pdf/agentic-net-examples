// Add Lime-Filled Arc with Olive Border to PDF
//
// Shows how to draw an arc shape with a lime fill and olive border using Aspose.Pdf and save the
// resulting PDF document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "arc_output.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Create a Graph that covers the whole page – a Graph is a BaseParagraph
            Graph graph = new Graph(page.PageInfo.Width, page.PageInfo.Height);

            // Define the arc parameters (center X/Y, radius, start angle, sweep angle)
            // Bounding rectangle was (100,500) – (200,600) => center (150,550), radius 50
            Arc arc = new Arc(150f, 550f, 50f, 0f, 180f);

            // Styling is done via GraphInfo. Use FromArgb because FromRgb expects values in the 0..1 range.
            arc.GraphInfo.FillColor = Color.FromArgb(255, 0, 255, 0);      // Lime fill (full opacity)
            arc.GraphInfo.Color = Color.FromArgb(255, 128, 128, 0);      // Olive border (stroke)
            arc.GraphInfo.LineWidth = 1f;                               // Optional border width

            // Add the arc to the graph, then add the graph to the page
            graph.Shapes.Add(arc);
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with arc saved to '{outputPath}'.");
    }
}
