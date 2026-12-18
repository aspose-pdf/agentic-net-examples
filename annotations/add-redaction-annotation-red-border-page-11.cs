// Add Redaction Annotation with Border Color to PDF Page
//
// Demonstrates loading a PDF, creating a redaction annotation with only the border color set to
// red, adding it to page 11, and saving the document.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 11 pages (1‑based indexing)
            if (doc.Pages.Count < 11)
            {
                Console.Error.WriteLine("The document does not contain page 11.");
                return;
            }

            // Define the rectangle for the redaction annotation (lower‑left x,y and upper‑right x,y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the redaction annotation – the constructor requires the target Page (or Document) as the first argument
            RedactionAnnotation redaction = new RedactionAnnotation(doc.Pages[11], rect)
            {
                BorderColor = Aspose.Pdf.Color.Red // Only the border colour is set
            };

            // Add the annotation to page 11
            doc.Pages[11].Annotations.Add(redaction);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Redaction annotation added and saved to '{outputPath}'.");
    }
}
