// Create Ink Annotation with Multiple Strokes
//
// Demonstrates how to load a PDF, add an InkAnnotation containing three separate stroke arrays on
// page 18, configure a solid border of width 1, and save the result as a new PDF.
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
        const string outputPath = "InkMultipleStrokes.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 18)
            {
                Console.Error.WriteLine("The document does not contain page 18.");
                return;
            }

            Page page = doc.Pages[18];

            // Define the annotation rectangle (llx, lly, urx, ury)
            Rectangle rect = new Rectangle(100, 500, 400, 800);

            // Create InkAnnotation using the Document‑based constructor (required by this API version)
            InkAnnotation ink = new InkAnnotation(doc, new List<Point[]>())
            {
                Rect = rect
            };

            // Configure a solid border with width 1 (Border requires the parent annotation in its ctor)
            ink.Border = new Border(ink)
            {
                Style = BorderStyle.Solid,
                Width = 1
            };

            // Stroke 1
            Point[] stroke1 = new Point[]
            {
                new Point(120, 520),
                new Point(150, 560),
                new Point(180, 540)
            };

            // Stroke 2
            Point[] stroke2 = new Point[]
            {
                new Point(200, 600),
                new Point(250, 650),
                new Point(300, 620)
            };

            // Stroke 3
            Point[] stroke3 = new Point[]
            {
                new Point(320, 700),
                new Point(350, 730),
                new Point(380, 710)
            };

            // Add strokes to the annotation
            ink.InkList.Add(stroke1);
            ink.InkList.Add(stroke2);
            ink.InkList.Add(stroke3);

            // Attach the annotation to the page
            page.Annotations.Add(ink);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Ink annotation with multiple strokes saved to '{outputPath}'.");
    }
}
