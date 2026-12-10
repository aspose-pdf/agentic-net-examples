// Add Positioned Orange Rectangle to PDF
//
// Demonstrates how to create a PDF, place a Graph at specific coordinates, and draw a solid orange
// rectangle inside it.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for deterministic disposal.
        using (var doc = new Document())
        {
            // Add a blank page to the document.
            Page page = doc.Pages.Add();

            // Create a Graph of size 100x100 points and position it at (100,150).
            // Use the double‑based constructor (the float overload is obsolete).
            var graph = new Graph(100.0, 100.0)
            {
                Left = 100,
                Top = 150
            };

            // Create a solid orange rectangle inside the Graph.
            // Use the drawing Rectangle (Aspose.Pdf.Drawing.Rectangle) – not Aspose.Pdf.Rectangle.
            Aspose.Pdf.Drawing.Rectangle rect = new Aspose.Pdf.Drawing.Rectangle(0, 0, 100, 100);
            // Styling is done via the shape's GraphInfo.
            rect.GraphInfo.FillColor = Color.FromRgb(1.0, 0.5, 0.0); // orange

            // Add the rectangle shape to the Graph.
            graph.Shapes.Add(rect);

            // Add the Graph to the page's paragraph collection.
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file.
            doc.Save("PositionedOrangeRect.pdf");
        }

        Console.WriteLine("PDF with positioned orange rectangle saved as 'PositionedOrangeRect.pdf'.");
    }
}