// Add Redaction Annotation with Gray Fill and Black Border
//
// Loads a PDF, creates a redaction annotation on page 5 with a gray fill color and black border,
// adds it to the page, and saves the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 5 pages
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document does not contain page 5.");
                return;
            }

            // Define the rectangle where the redaction will appear (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the redaction annotation
            RedactionAnnotation redaction = new RedactionAnnotation(doc.Pages[5], rect)
            {
                // Set fill color to gray and border color to black using Aspose.Pdf.Color
                FillColor   = Aspose.Pdf.Color.Gray,
                BorderColor = Aspose.Pdf.Color.Black
            };

            // Add the annotation to page 5
            doc.Pages[5].Annotations.Add(redaction);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Redaction annotation added and saved to '{outputPath}'.");
    }
}