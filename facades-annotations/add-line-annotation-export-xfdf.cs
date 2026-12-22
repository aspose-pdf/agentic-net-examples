// Add Line Annotation and Export to XFDF
//
// Shows how to add a line annotation to a PDF page and then export all annotations to an XFDF file
// using Aspose.Pdf.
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
        const string inputPdf  = "input.pdf";
        const string outputPdf = "annotated.pdf";
        const string xfdfPath  = "annotations.xfdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Load the PDF and add a Line annotation to page 1
        // ------------------------------------------------------------
        Document doc = new Document(inputPdf);
        Page page = doc.Pages[1];

        // Define the annotation rectangle (lower‑left X/Y, upper‑right X/Y)
        Rectangle rect = new Rectangle(100, 500, 300, 400);
        // Define the line end points (absolute coordinates in the page space)
        Point start = new Point(100, 500);
        Point end   = new Point(300, 400);

        // Create the line annotation using the constructor that accepts page, rectangle, start and end points
        LineAnnotation line = new LineAnnotation(page, rect, start, end)
        {
            // Annotation appearance properties
            Color    = Aspose.Pdf.Color.Red,               // border colour of the annotation
            Contents = "Sample line annotation" // optional tooltip text
        };
        // Set line‑specific visual settings directly (LineProperties does not exist in older versions)
        line.Border = new Border(line) { Width = 2 };
        // Optional: arrow styles can be set via StartingStyle / EndingStyle if needed
        // line.StartingStyle = LineEnding.None;
        // line.EndingStyle   = LineEnding.None;

        // Add the annotation to the page
        page.Annotations.Add(line);

        // Save the PDF that now contains the annotation
        doc.Save(outputPdf);

        // ------------------------------------------------------------
        // 2. Export all annotations to XFDF using the Document API
        // ------------------------------------------------------------
        // The PdfContentEditor class in older releases does not expose ExportAnnotations.
        // Use Document.ExportAnnotationsToXfdf instead.
        Document annotatedDoc = new Document(outputPdf);
        annotatedDoc.ExportAnnotationsToXfdf(xfdfPath);

        Console.WriteLine($"Annotated PDF saved to '{outputPdf}'.");
        Console.WriteLine($"Annotations exported to XFDF at '{xfdfPath}'.");
    }
}
