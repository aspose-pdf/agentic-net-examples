// Add Circle Annotation with Popup Note to PDF
//
// Demonstrates how to load a PDF, create a circle annotation with a light gray interior and 40%
// opacity, attach a popup note, and save the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "CircleWithPopup.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure we work with the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Define the rectangle that bounds the circle annotation
            // (llx, lly, urx, ury) – adjust as needed
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 700);

            // Create the circle annotation
            CircleAnnotation circle = new CircleAnnotation(page, rect)
            {
                // Light gray interior color (cross‑platform Aspose.Pdf.Color)
                InteriorColor = Aspose.Pdf.Color.LightGray,
                // Opacity value between 0 (transparent) and 1 (opaque)
                Opacity = 0.4f
            };

            // Create a popup annotation linked to the circle
            PopupAnnotation popup = new PopupAnnotation(page, rect)
            {
                // Title is not available on PopupAnnotation in older Aspose.Pdf versions, so it is omitted.
                // Text displayed inside the popup
                Contents = "Circle note"
            };

            // Associate the popup with the circle annotation
            circle.Popup = popup;

            // Add the circle (which now contains the popup) to the page's annotations collection
            page.Annotations.Add(circle);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Circle annotation with popup saved to '{outputPath}'.");
    }
}
