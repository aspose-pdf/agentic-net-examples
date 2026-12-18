// Add Line Annotation with Arrow to PDF
//
// Shows how to load a PDF, create a line annotation with a start arrow, set its width via a border,
// and save the updated document using Aspose.Pdf.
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
        const string outputPath = "LineAdded.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Get the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Define the annotation rectangle that encloses the line
            Rectangle rect = new Rectangle(100, 200, 300, 400);

            // Create the line annotation with start and end points
            LineAnnotation line = new LineAnnotation(page, rect,
                new Point(100, 200),   // start point
                new Point(300, 400))   // end point
            {
                // Set line color
                Color = Color.Black,
                // Arrow at the start, none at the end
                StartingStyle = LineEnding.OpenArrow,
                EndingStyle   = LineEnding.None
            };

            // Set line width via the Border object (LineAnnotation does not expose LineWidth directly)
            line.Border = new Border(line) { Width = 2 };

            // Add the annotation to the page
            page.Annotations.Add(line);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Line annotation added and saved to '{outputPath}'.");
    }
}
