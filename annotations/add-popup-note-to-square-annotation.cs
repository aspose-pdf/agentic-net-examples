// Add Square Annotation with Popup Note to PDF
//
// Demonstrates how to create a red square annotation, attach a popup annotation containing detailed
// information, and save the modified PDF using Aspose.Pdf.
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
        const string outputPath = "SquarePopup.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Define the rectangle for the square annotation (lower‑left x,y and upper‑right x,y)
            Rectangle squareRect = new Rectangle(100, 500, 200, 600);

            // Create a SquareAnnotation and set its visual properties
            SquareAnnotation square = new SquareAnnotation(page, squareRect)
            {
                Color    = Color.Red,          // Border color
                Title    = "Square Annotation",            // Tooltip title
                Contents = "This is a square annotation." // Visible text when opened
            };

            // Define a rectangle for the popup note (positioned near the square)
            Rectangle popupRect = new Rectangle(210, 500, 350, 650);

            // Create a PopupAnnotation and attach it to the square annotation
            PopupAnnotation popup = new PopupAnnotation(page, popupRect)
            {
                // The Title property is not available on PopupAnnotation in older Aspose.Pdf versions.
                // Omit it to keep the code compatible.
                Contents = "Detailed information about the square annotation."
            };
            popup.Parent = square; // Link the popup to its parent markup annotation

            // Add both annotations to the page's annotation collection
            page.Annotations.Add(square);
            page.Annotations.Add(popup);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with Square and Popup annotations saved to '{outputPath}'.");
    }
}
