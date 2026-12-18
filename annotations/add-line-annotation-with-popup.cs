// Add Line Annotation with Popup to PDF
//
// Demonstrates how to create a LineAnnotation, attach a PopupAnnotation to it, add both to a PDF
// page, and save the document using Aspose.Pdf.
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

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Get the first page (pages are 1‑based)
            Page page = doc.Pages[1];

            // Define the rectangle that bounds the line annotation
            // Fully qualified to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle lineRect = new Aspose.Pdf.Rectangle(100, 500, 300, 500);

            // Create the line annotation – the constructor expects the start and end points
            LineAnnotation lineAnno = new LineAnnotation(
                page,
                lineRect,
                new Aspose.Pdf.Point(100, 500),
                new Aspose.Pdf.Point(300, 500))
            {
                // Visual properties
                Color = Aspose.Pdf.Color.Blue,
                Width = 2,
                // Arrow head at the end of the line
                EndingStyle = LineEnding.ClosedArrow,
                StartingStyle = LineEnding.None
            };

            // Create a popup annotation that will appear when the line is selected
            // The popup rectangle defines where the popup window will be shown
            Aspose.Pdf.Rectangle popupRect = new Aspose.Pdf.Rectangle(320, 500, 520, 600);
            PopupAnnotation popupAnno = new PopupAnnotation(page, popupRect)
            {
                // Set the popup's contents (Title property is not available in this version)
                Contents = "This is a line annotation with a popup."
            };

            // Associate the popup with the line annotation
            lineAnno.Popup = popupAnno;

            // Add both annotations to the page's annotation collection
            page.Annotations.Add(lineAnno);
            page.Annotations.Add(popupAnno);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with line and popup annotations to '{outputPath}'.");
    }
}
