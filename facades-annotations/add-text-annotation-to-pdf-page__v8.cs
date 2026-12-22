// Add Text Annotation with Author to PDF Page
//
// Demonstrates loading a PDF, binding it with PdfAnnotationEditor, creating a TextAnnotation on
// page 5, setting the author (Title) to "Alice", and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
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

        // Load the PDF document.
        using (Document doc = new Document(inputPath))
        {
            // Create the annotation editor and bind the loaded document.
            using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
            {
                editor.BindPdf(doc);

                // Define the annotation rectangle (llx, lly, urx, ury).
                Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

                // Create a TextAnnotation for page 5.
                // "Title" is the property that represents the author of the annotation.
                TextAnnotation txtAnn = new TextAnnotation(doc.Pages[5], rect)
                {
                    Title    = "Alice",
                    Contents = "Sample annotation"
                };

                // Add the annotation only to page 5 using ModifyAnnotations.
                editor.ModifyAnnotations(5, 5, txtAnn);
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with text annotation saved to '{outputPath}'.");
    }
}
