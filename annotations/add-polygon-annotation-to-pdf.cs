// Add Polygon Annotation to PDF
//
// Demonstrates loading a PDF, creating a polygon annotation with specified vertices, setting its
// title, color, opacity and bounding rectangle, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Drawing; // for Point

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "PolygonArea.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Get the first page (pages are 1‑based)
            Page page = doc.Pages[1];

            // Define the vertices of the polygon
            Point[] vertices = new Point[]
            {
                new Point(100, 100),
                new Point(150, 200),
                new Point(200, 100)
            };

            // Create the polygon annotation – the constructor expects the Document and the vertices array
            PolygonAnnotation polygon = new PolygonAnnotation(doc, vertices)
            {
                Title = "Area",                     // Annotation title
                Color = Aspose.Pdf.Color.Green,      // Border color
                Opacity = 0.5f                       // Optional: semi‑transparent fill
            };

            // Set the rectangle that bounds the annotation (required for positioning)
            polygon.Rect = new Aspose.Pdf.Rectangle(90, 90, 210, 210);

            // Attach the annotation to the page
            page.Annotations.Add(polygon);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Polygon annotation added and saved to '{outputPath}'.");
    }
}
