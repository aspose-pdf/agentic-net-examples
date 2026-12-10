// Add HTTPS Link Annotation to PDF
//
// Shows how to create a clickable link annotation that opens a secure HTTPS URL, customize its
// border color, and save the modified PDF using Aspose.Pdf.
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
        const string linkUrl = "https://secure.example.com";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Choose the page to place the link annotation (first page in this example)
            Page page = doc.Pages[1];

            // Define the rectangle area for the clickable link (coordinates in points)
            // Fully qualified to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 700, 300, 720);

            // Create the link annotation
            LinkAnnotation link = new LinkAnnotation(page, rect)
            {
                // Set the action to open the HTTPS URL
                Action = new GoToURIAction(linkUrl),
                // Set the border colour (border colour is controlled by the annotation itself)
                Color = Aspose.Pdf.Color.Blue
            };

            // Border must be created with the parent annotation and configured separately
            link.Border = new Border(link) { Width = 1, Style = BorderStyle.Solid };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with link annotation to '{outputPath}'.");
    }
}
