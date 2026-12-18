// Add Highlight Annotation and Export to XFDF
//
// Demonstrates loading a PDF, creating a yellow highlight annotation on the first page, exporting
// all annotations to an XFDF file via a FileStream, and saving the modified PDF.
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
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string xfdfPath = "highlights.xfdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Create a highlight annotation over a rectangle region
            // Fully qualify Rectangle to avoid ambiguity with System.Drawing
            HighlightAnnotation highlight = new HighlightAnnotation(
                page,
                new Aspose.Pdf.Rectangle(100, 500, 300, 520) // llx, lly, urx, ury
            );

            // Use Aspose.Pdf.Color (cross‑platform) for the highlight color
            highlight.Color = Aspose.Pdf.Color.Yellow;

            // Add the annotation to the page
            page.Annotations.Add(highlight);

            // Export all annotations (including the highlight) to XFDF
            // The core API provides ExportAnnotationsToXfdf; no XfdfSaveOptions class exists.
            using (FileStream xfdfStream = new FileStream(xfdfPath, FileMode.Create, FileAccess.Write))
            {
                doc.ExportAnnotationsToXfdf(xfdfStream);
            }

            // Retrieve and display the XFDF content
            string xfdfContent = File.ReadAllText(xfdfPath);
            Console.WriteLine("XFDF Export:");
            Console.WriteLine(xfdfContent);

            // Save the modified PDF back to disk
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPdfPath}'.");
    }
}
