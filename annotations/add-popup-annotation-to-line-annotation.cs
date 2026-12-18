// Add Popup Annotation to a Line Annotation
//
// The example loads a PDF, creates a line annotation, attaches a popup annotation with custom
// contents, and saves the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one page to work with
            Page page = doc.Pages[1];

            // Create a line annotation (coordinates are in points)
            Rectangle lineRect = new Rectangle(100, 700, 300, 600);
            // The constructor requires the start and end points as arguments
            LineAnnotation line = new LineAnnotation(page, lineRect,
                new Point(100, 700), new Point(300, 600));
            line.Color = Color.Blue;
            // Optional: explicitly set the start/end points (they are already set by the ctor)
            line.Starting = new Point(100, 700);
            line.Ending   = new Point(300, 600);
            // Optional: define arrow styles if desired
            line.StartingStyle = LineEnding.None;
            line.EndingStyle   = LineEnding.None;

            // Create a popup annotation that will appear when the line is selected
            Rectangle popupRect = new Rectangle(320, 620, 520, 720);
            PopupAnnotation popup = new PopupAnnotation(page, popupRect)
            {
                Contents = "This is a popup attached to the line annotation."
            };

            // Associate the popup with the line annotation
            line.Popup = popup;

            // Add the line annotation (which now contains the popup) to the page
            page.Annotations.Add(line);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with popup annotation to '{outputPath}'.");
    }
}
