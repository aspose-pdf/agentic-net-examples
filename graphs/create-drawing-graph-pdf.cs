// Create Drawing Graph in PDF
//
// Demonstrates how to create a Graph with shapes and text, add it to a PDF page using Aspose.Pdf,
// and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

// Alias to disambiguate the Rectangle type used for drawing shapes
using DrawRect = Aspose.Pdf.Drawing.Rectangle;

class Program
{
    static void Main()
    {
        const string outputPath = "graph.pdf";

        // Ensure the output directory exists (System.IO.Path is fully qualified to avoid ambiguity with Aspose.Pdf.Drawing.Path)
        string outputDir = System.IO.Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Graph constructor expects double parameters (width, height). The float overload is obsolete.
            Graph graph = new Graph(600.0, 400.0)
            {
                Left = 0,
                Top = 0
            };

            // Diagonal line – styling is done via GraphInfo
            Line line = new Line(new float[] { 50, 50, 550, 350 });
            line.GraphInfo.Color = Color.Black;
            line.GraphInfo.LineWidth = 2;
            graph.Shapes.Add(line);

            // Rectangle with fill – use the drawing Rectangle (aliased as DrawRect)
            DrawRect rect = new DrawRect(150, 100, 300, 200);
            rect.GraphInfo.Color = Color.Blue;          // Stroke color
            rect.GraphInfo.FillColor = Color.LightGray; // Fill color
            rect.GraphInfo.LineWidth = 1.5f;
            graph.Shapes.Add(rect);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Text label – TextState is read‑only, so modify its properties instead of assigning a new instance
            TextFragment txt = new TextFragment("Sample Graph")
            {
                Position = new Position(200, 380)
            };
            txt.TextState.FontSize = 20;
            txt.TextState.FontStyle = FontStyles.Bold;
            txt.TextState.ForegroundColor = Color.DarkRed;
            page.Paragraphs.Add(txt);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with drawing graph saved to '{outputPath}'.");
    }
}
