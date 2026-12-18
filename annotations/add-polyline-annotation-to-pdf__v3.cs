// Add Brown Polyline Annotation (Boundary) to PDF
//
// Demonstrates loading a PDF, creating a polyline annotation titled "Boundary" with a brown color
// and a 2‑point border, adding it to the first page, and saving the result.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "BoundaryPolyline.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The PDF has no pages.");
                return;
            }

            // Work with the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Define the annotation rectangle (full page size in this example)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(
                page.MediaBox.LLX,
                page.MediaBox.LLY,
                page.MediaBox.URX,
                page.MediaBox.URY);

            // Define the polyline vertices (example rectangle shape)
            Point[] vertices = new Point[]
            {
                new Point(100, 100),
                new Point(400, 100),
                new Point(400, 300),
                new Point(100, 300),
                new Point(100, 100) // close the shape
            };

            // Create the polyline annotation – the constructor requires the vertices array
            PolylineAnnotation polyline = new PolylineAnnotation(page, rect, vertices)
            {
                Title = "Boundary",
                // Brown color (RGB values approx. 0.6, 0.4, 0.2)
                Color = Aspose.Pdf.Color.FromRgb(0.6, 0.4, 0.2)
            };

            // Set the border width (BorderWidth property does not exist; use Border object)
            polyline.Border = new Border(polyline) { Width = 2 };

            // Add the annotation to the page
            page.Annotations.Add(polyline);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved annotated PDF to '{outputPath}'.");
    }
}
