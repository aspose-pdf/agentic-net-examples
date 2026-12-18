// Add Gold Star Polygon Annotation to PDF Page
//
// Demonstrates loading a PDF, creating a star‑shaped polygon annotation with a gold interior,
// adding it to page 13, and saving the modified document.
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
        const string outputPath = "StarPolygon.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 13 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 13)
            {
                Console.Error.WriteLine("The document contains fewer than 13 pages.");
                return;
            }

            Page page = doc.Pages[13];

            // Define the points of a star shape
            Point[] starPoints = new Point[]
            {
                new Point(100, 700),
                new Point(120, 750),
                new Point(140, 700),
                new Point(190, 700),
                new Point(150, 670),
                new Point(170, 620),
                new Point(120, 650),
                new Point(70, 620),
                new Point(90, 670),
                new Point(50, 700)
            };

            // Create a polygon annotation. The constructor expects a Document (or Page in newer versions).
            PolygonAnnotation polygon = new PolygonAnnotation(doc, starPoints);
            polygon.InteriorColor = Color.Gold;

            // Set a thin border – pass the annotation itself to the Border constructor.
            polygon.Border = new Border(polygon) { Width = 1 };

            // Add the annotation to the page
            page.Annotations.Add(polygon);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotated PDF saved as '{outputPath}'.");
    }
}
