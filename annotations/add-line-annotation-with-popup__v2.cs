// Add Line Annotation with Popup to PDF
//
// Shows how to create a line annotation, attach a popup annotation containing custom text, add them
// to a page, and save the PDF using Aspose.Pdf.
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

        // Open the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Work with the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Define the line geometry (lower‑left x/y, upper‑right x/y)
            Rectangle lineRect = new Rectangle(100, 500, 300, 500);
            // Define the start and end points of the line
            Point start = new Point(100, 500);
            Point end = new Point(300, 500);

            // Create the line annotation using the correct constructor
            LineAnnotation line = new LineAnnotation(page, lineRect, start, end)
            {
                Color = Color.Blue,
                StartingStyle = LineEnding.None,
                EndingStyle = LineEnding.OpenArrow
            };

            // Define a rectangle for the popup annotation
            Rectangle popupRect = new Rectangle(320, 520, 520, 620);

            // Create the popup annotation (Title property may not exist in older versions, so it is omitted)
            PopupAnnotation popup = new PopupAnnotation(page, popupRect)
            {
                Contents = "This is a popup attached to the line annotation."
            };

            // Associate the popup with the line annotation
            line.Popup = popup;

            // Add both annotations to the page
            page.Annotations.Add(line);
            page.Annotations.Add(popup);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with line annotation: {outputPath}");
    }
}
