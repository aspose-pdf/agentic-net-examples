// Add Hyperlink Annotation without Border to PDF
//
// Demonstrates loading a PDF, creating a LinkAnnotation with a GoToURIAction, setting its border
// width to zero to hide the border, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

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
        const string url = "https://www.example.com";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Use the first page (change index if needed)
            Page page = doc.Pages[1];

            // Define the clickable area (coordinates in points, lower‑left origin)
            // Example rectangle: lower‑left (100, 500), upper‑right (300, 520)
            Rectangle rect = new Rectangle(100, 500, 300, 520);

            // Create a hyperlink annotation using the correct action type
            LinkAnnotation link = new LinkAnnotation(page, rect);
            link.Action = new GoToURIAction(url);

            // Hide the annotation border
            link.Border.Width = 0;

            // Add the annotation to the page
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Hyperlink added and saved to '{outputPath}'.");
    }
}
