// Add Circle Annotation with Popup Note to PDF
//
// Demonstrates loading a PDF, creating a CircleAnnotation, attaching a PopupAnnotation as a note to
// it, and saving the result as a new PDF file.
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
        const string outputPath = "CircleWithNote.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("Document contains no pages.");
                return;
            }

            // 1‑based page indexing
            Page page = doc.Pages[1];

            // Define the rectangle for the annotations (lower‑left x/y, upper‑right x/y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 200, 600);

            // Create a CircleAnnotation
            CircleAnnotation circle = new CircleAnnotation(page, rect);
            circle.Color = Aspose.Pdf.Color.Yellow; // optional visual cue
            circle.Contents = "Figure annotation";

            // Add the circle to the page
            page.Annotations.Add(circle);

            // Create a PopupAnnotation linked to the circle
            PopupAnnotation popup = new PopupAnnotation(page, rect);
            popup.Contents = "Check figure";
            popup.Parent = circle; // associate popup with the circle annotation

            // Add the popup to the page
            page.Annotations.Add(popup);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotated PDF saved to '{outputPath}'.");
    }
}