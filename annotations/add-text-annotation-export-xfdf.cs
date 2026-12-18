// Export Text Annotations to XFDF and Save PDF
//
// Demonstrates loading a PDF, adding a text annotation, exporting all text annotations to an XFDF
// file via a FileStream, and saving the modified PDF.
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
        const string outputPdf = "output.pdf";
        const string xfdfPath  = "annotations.xfdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Add a text annotation to the first page
            Page page = doc.Pages[1];
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);
            TextAnnotation annotation = new TextAnnotation(page, rect)
            {
                Title    = "Note",
                Contents = "This is a text annotation.",
                Open     = true,
                Icon     = TextIcon.Note
            };
            page.Annotations.Add(annotation);

            // Export all text annotations to XFDF via a FileStream
            using (FileStream xfdfStream = new FileStream(xfdfPath, FileMode.Create, FileAccess.Write))
            {
                // The ExportAnnotationsToXfdf method writes XFDF directly; no options class is required.
                doc.ExportAnnotationsToXfdf(xfdfStream);
            }

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine("PDF saved and annotations exported to XFDF.");
    }
}
