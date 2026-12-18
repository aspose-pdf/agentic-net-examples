// Add Polygon Annotation with Styling to PDF
//
// Demonstrates loading a PDF, creating a polygon annotation with a title, border and fill colors,
// opacity, and saving the result.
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
        const string outputPath = "PolygonRegion.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Work with the first page (pages are 1‑based)
            Page page = doc.Pages[1];

            // Define the polygon vertices as an array (required by the constructor)
            Point[] vertices = new Point[]
            {
                new Point(100, 500),
                new Point(200, 500),
                new Point(200, 400),
                new Point(100, 400)
            };

            // Create the polygon annotation. In this version of Aspose.PDF the constructor
            // expects a Document as the first argument, not a Page.
            PolygonAnnotation polygon = new PolygonAnnotation(doc, vertices)
            {
                Title = "Region",
                Color = Color.Teal,          // border color
                InteriorColor = Color.Cyan,  // fill color
                Opacity = 0.5f
            };

            // Add the annotation to the desired page
            page.Annotations.Add(polygon);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Polygon annotation added and saved to '{outputPath}'.");
    }
}
