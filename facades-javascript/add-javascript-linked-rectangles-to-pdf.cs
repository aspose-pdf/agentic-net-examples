// Add Interactive JavaScript Rectangles to PDF
//
// Demonstrates loading a PDF, drawing visible rectangle annotations, and attaching JavaScript link
// actions to the same areas using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades javascript), compile-tested before publishing.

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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF document.
        Document pdf = new Document(inputPath);

        // Add several rectangles, each with its own JavaScript action.
        AddRectangleWithJs(pdf, 1, 100, 700, 200, 750, "app.alert('Rectangle 1 clicked');");
        AddRectangleWithJs(pdf, 1, 220, 700, 320, 750, "app.alert('Rectangle 2 clicked');");
        AddRectangleWithJs(pdf, 1, 340, 700, 440, 750, "app.alert('Rectangle 3 clicked');");

        // Save the modified PDF.
        pdf.Save(outputPath);
        Console.WriteLine($"PDF saved with interactive rectangles to '{outputPath}'.");
    }

    // Helper to draw a visible rectangle and attach a JavaScript link to the same area.
    static void AddRectangleWithJs(Document pdf, int pageNumber,
                                  double llx, double lly, double urx, double ury,
                                  string javaScript)
    {
        // Get the target page (pages are 1‑based).
        Page page = pdf.Pages[pageNumber];

        // 1️⃣ Visual rectangle (border only). Use SquareAnnotation for a simple box.
        var borderRect = new SquareAnnotation(page, new Aspose.Pdf.Rectangle(llx, lly, urx, ury))
        {
            // No fill colour – only a border.
            Color = Aspose.Pdf.Color.Transparent
        };
        // Define border appearance (width). Border colour is set on the annotation itself.
        borderRect.Border = new Border(borderRect) { Width = 1 };
        borderRect.Color = Aspose.Pdf.Color.Black;
        page.Annotations.Add(borderRect);

        // 2️⃣ JavaScript link covering the same rectangle area.
        var jsLink = new LinkAnnotation(page, new Aspose.Pdf.Rectangle(llx, lly, urx, ury))
        {
            Action = new JavascriptAction(javaScript)
        };
        page.Annotations.Add(jsLink);
    }
}
