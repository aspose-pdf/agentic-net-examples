// Add Orange Polyline Annotation to PDF
//
// Loads an existing PDF, creates a polyline annotation titled "Route" with orange color and 0.7
// opacity, adds it to the first page, and saves the result as PolylineRoute.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "PolylineRoute.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Get the first page (1‑based index)
            Page page = doc.Pages[1];

            // Rectangle that defines the annotation's clickable area (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 100, 500, 500);

            // Vertices that make up the polyline shape
            Point[] vertices = new Point[]
            {
                new Point(100, 100),
                new Point(200, 300),
                new Point(400, 200),
                new Point(500, 400)
            };

            // Create the polyline annotation – the constructor requires the vertices array
            PolylineAnnotation polyline = new PolylineAnnotation(page, rect, vertices)
            {
                Title   = "Route",
                Color   = Aspose.Pdf.Color.FromRgb(1.0f, 0.5f, 0.0f), // orange
                Opacity = 0.7f
            };

            // Attach the annotation to the page
            page.Annotations.Add(polyline);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Polyline annotation added and saved to '{outputPath}'.");
    }
}
