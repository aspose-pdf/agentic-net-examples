// Redact PDF Page with Overlay Text
//
// Demonstrates loading a PDF, adding a RedactionAnnotation with overlay text "Top Secret" on page
// 9, applying the redaction, and saving the result.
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
        const string outputPath = "redacted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 9 exists (pages are 1‑based)
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document contains fewer than 9 pages.");
                return;
            }

            // Define the area to be redacted (coordinates in points)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the redaction annotation on page 9
            RedactionAnnotation redaction = new RedactionAnnotation(doc.Pages[9], rect);
            redaction.OverlayText = "Top Secret";
            redaction.FillColor = Aspose.Pdf.Color.Black; // optional fill color

            // Add the annotation to the page
            doc.Pages[9].Annotations.Add(redaction);

            // Apply the redaction so the content is removed
            redaction.Redact();

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Redacted PDF saved to '{outputPath}'.");
    }
}