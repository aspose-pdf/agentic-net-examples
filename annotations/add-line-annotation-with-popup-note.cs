// Add Line Annotation with Popup Note to PDF
//
// Shows how to create a line annotation linked to a popup annotation containing detailed notes and
// save the modified PDF using Aspose.Pdf.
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

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Work with the first page (change index as needed)
            Page page = doc.Pages[1];

            // Define the bounding rectangle for the line annotation
            Aspose.Pdf.Rectangle lineRect = new Aspose.Pdf.Rectangle(100, 500, 300, 400);

            // Correct constructor: (Page, Rectangle, startPoint, endPoint)
            LineAnnotation line = new LineAnnotation(
                page,
                lineRect,
                new Point(100, 500),
                new Point(300, 400)
            );
            line.Color = Color.Red;
            line.Title = "Line Note";
            line.Contents = "This is a line annotation with a linked popup.";
            // Optional arrow styles
            line.StartingStyle = LineEnding.None;
            line.EndingStyle = LineEnding.ClosedArrow;
            // Set a visible border (required to use Border class)
            line.Border = new Border(line) { Width = 1 };

            // Create a popup annotation that will be linked to the line
            Aspose.Pdf.Rectangle popupRect = new Aspose.Pdf.Rectangle(320, 520, 520, 420);
            PopupAnnotation popup = new PopupAnnotation(page, popupRect)
            {
                Contents = "Detailed note for the line annotation.",
                Open = false // keep the popup closed initially
            };

            // Link the popup to the line annotation
            line.Popup = popup;

            // Add both annotations to the page (popup must also be part of the page's annotation collection)
            page.Annotations.Add(line);
            page.Annotations.Add(popup);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with line and popup annotations to '{outputPath}'.");
    }
}
