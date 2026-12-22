// Add Text Annotation to PDF Page
//
// Shows how to load a PDF, create a TextAnnotation with a title on page 1, add it to the page's
// annotations collection, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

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

        try
        {
            // Load the PDF with the high‑level Document API (PdfContentEditor does not expose AddTextAnnotation)
            Document pdf = new Document(inputPath);

            // Define the annotation rectangle (lower‑left X/Y, upper‑right X/Y)
            double llx = 100; // lower‑left X
            double lly = 500; // lower‑left Y
            double urx = 300; // upper‑right X
            double ury = 550; // upper‑right Y

            // Create a TextAnnotation on page 1
            TextAnnotation note = new TextAnnotation(pdf.Pages[1], new Rectangle(llx, lly, urx, ury))
            {
                Title = "Note",
                Contents = "This is a note."
            };

            // Add the annotation to the page's annotation collection
            pdf.Pages[1].Annotations.Add(note);

            // Save the modified PDF
            pdf.Save(outputPath);

            Console.WriteLine($"PDF saved with annotation to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
