// Add Open Text Annotation to PDF
//
// Shows how to load a PDF, create a TextAnnotation with the Open property set to true, add it to a
// page, and save the updated document.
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
        const string outputPath = "annotated_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Choose the page to add the annotation (first page in this example)
            Page page = doc.Pages[1];

            // Define the annotation rectangle (llx, lly, urx, ury) using the Aspose.Pdf.Rectangle type
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a TextAnnotation, set its properties, and add it to the page
            TextAnnotation annotation = new TextAnnotation(page, rect)
            {
                Title    = "Note Title",
                Contents = "This is an open text annotation.",
                Open     = true,                     // Open property set to true
                Icon     = TextIcon.Note
            };

            page.Annotations.Add(annotation);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with annotation to '{outputPath}'.");
    }
}