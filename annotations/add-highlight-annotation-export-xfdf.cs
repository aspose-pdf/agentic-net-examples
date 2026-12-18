// Add Highlight Annotation and Export Annotations to XFDF
//
// Loads a PDF, adds a yellow highlight annotation on the first page, exports all annotations to
// XFDF using a MemoryStream, and saves the updated PDF.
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
            // Create a highlight annotation on the first page
            // Rectangle coordinates are in points (1/72 inch), lower‑left to upper‑right
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 700, 300, 720);
            HighlightAnnotation highlight = new HighlightAnnotation(doc.Pages[1], rect)
            {
                // Use Aspose.Pdf.Color for cross‑platform compatibility
                Color = Aspose.Pdf.Color.Yellow,
                // Optional: set a comment that will appear in the annotation popup
                Title = "Highlight",
                Contents = "Important text highlighted."
            };

            // Add the annotation to the page's annotation collection
            doc.Pages[1].Annotations.Add(highlight);

            // Export all annotations (including the highlight) to XFDF via a MemoryStream
            using (MemoryStream xfdfStream = new MemoryStream())
            {
                // The core API provides ExportAnnotationsToXfdf for XFDF output
                doc.ExportAnnotationsToXfdf(xfdfStream);
                // For demonstration you could write the XFDF to a file or process it further
                // Example: File.WriteAllBytes("annotations.xfdf", xfdfStream.ToArray());
            }

            // Save the modified PDF back to disk
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with highlight annotation to '{outputPath}'.");
    }
}
