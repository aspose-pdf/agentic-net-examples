// Add Diagonal Line Annotation with Arrow to PDF
//
// Loads an existing PDF, creates a line annotation from (50,50) to (400,400) with an open arrow at
// the end, and saves the result as DiagonalLine.pdf.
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
        const string outputPath = "DiagonalLine.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Get the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Bounding rectangle for the annotation (required by the API)
            Rectangle rect = new Rectangle(50, 50, 400, 400);

            // Create a line annotation – the constructor requires start and end points
            LineAnnotation line = new LineAnnotation(page, rect,
                new Point(50, 50),   // start point
                new Point(400, 400)  // end point
            );

            // Arrowhead at the end of the line
            line.EndingStyle = LineEnding.OpenArrow;   // use EndingStyle, not EndLineEnding
            line.StartingStyle = LineEnding.None;      // optional – no arrow at the start

            // Optional: set line colour
            line.Color = Color.Blue;

            // Add the annotation to the page
            page.Annotations.Add(line);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotated PDF saved to '{outputPath}'.");
    }
}
