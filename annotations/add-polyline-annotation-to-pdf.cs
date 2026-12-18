// Add Polyline Annotation with Opacity to PDF
//
// Demonstrates loading a PDF, creating a PolylineAnnotation with specified vertices, subject and
// opacity, adding it to a page, and saving the result.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Drawing; // for GraphInfo, Color, etc.

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "PolylinePath.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The PDF has no pages.");
                return;
            }

            Page page = doc.Pages[1];

            // Annotation rectangle (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle annRect = new Aspose.Pdf.Rectangle(50, 50, 150, 150);

            // Vertices for the polyline
            Aspose.Pdf.Point[] vertices = new Aspose.Pdf.Point[]
            {
                new Aspose.Pdf.Point(50, 50),
                new Aspose.Pdf.Point(100, 150),
                new Aspose.Pdf.Point(150, 50)
            };

            // Create the polyline annotation with the required vertices parameter
            PolylineAnnotation polyline = new PolylineAnnotation(page, annRect, vertices)
            {
                Subject = "Path",
                Opacity = 0.8f
            };

            // Add the annotation to the page
            page.Annotations.Add(polyline);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Polyline annotation added and saved to '{outputPath}'.");
    }
}
