// Add Sticky Note Annotation and Export to XFDF
//
// The example loads a PDF, adds a sticky note (text annotation) to the first page, exports all
// annotations to an XFDF file, and saves the updated PDF.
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
        const string outputPdfPath = "output.pdf";
        const string xfdfPath = "annotations.xfdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a sticky note (TextAnnotation) to the first page
            // Rectangle: lower-left (llx, lly) and upper-right (urx, ury) coordinates
            Rectangle rect = new Rectangle(100, 500, 200, 600);
            TextAnnotation sticky = new TextAnnotation(doc.Pages[1], rect)
            {
                Title    = "Note",
                Contents = "This is a sticky annotation.",
                Icon     = TextIcon.Note,
                Open     = true
            };
            doc.Pages[1].Annotations.Add(sticky);

            // Export all annotations (including the sticky note) to XFDF using a FileStream
            using (FileStream xfdfStream = new FileStream(xfdfPath, FileMode.Create, FileAccess.Write))
            {
                doc.ExportAnnotationsToXfdf(xfdfStream);
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine("PDF processed: annotation added, XFDF exported.");
    }
}