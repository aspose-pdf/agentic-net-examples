// Add JavaScript Actions and Link Annotation to PDF
//
// The example loads an existing PDF, sets a document‑level JavaScript action that runs when the
// file is opened, adds a clickable rectangle annotation that triggers JavaScript, and saves the
// modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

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
            // Add a document‑level JavaScript that runs when the PDF is opened
            doc.OpenAction = new JavascriptAction("app.alert('Document opened');");

            // Choose the first page (pages are 1‑based)
            Page page = doc.Pages[1];

            // Define the rectangle area for the clickable link (coordinates in points)
            // Fully qualify Rectangle to avoid ambiguity with System.Drawing
            Aspose.Pdf.Rectangle linkRect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a link annotation that executes JavaScript when clicked
            LinkAnnotation link = new LinkAnnotation(page, linkRect)
            {
                Action = new JavascriptAction("app.alert('Rectangle clicked');")
            };

            // Add the annotation to the page
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
