// Redact PDF Using Redaction Annotation
//
// Demonstrates loading a PDF, adding a RedactionAnnotation with a LightBlue fill color, applying
// the redaction, and saving the result.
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
        const string outputPath = "redacted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Define the area to be redacted (lower‑left x/y, upper‑right x/y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the redaction annotation on the selected page
            RedactionAnnotation redaction = new RedactionAnnotation(page, rect);

            // Set the fill color to LightBlue using Aspose.Pdf.Color (cross‑platform)
            redaction.FillColor = Aspose.Pdf.Color.LightBlue;

            // Attach the annotation to the page
            page.Annotations.Add(redaction);

            // Apply the redaction for this annotation
            redaction.Redact();

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Redacted PDF saved to '{outputPath}'.");
    }
}
