// Add Sticky Note Annotation to PDF
//
// Shows how to load a PDF, place a TextAnnotation (sticky note) on the first page, read its
// properties, and save the updated document.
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

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Define the annotation rectangle (lower‑left x,y and upper‑right x,y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 200, 550);

            // Create a sticky note (text annotation) and set its properties
            TextAnnotation sticky = new TextAnnotation(page, rect)
            {
                Title = "Note",
                Contents = "This is a sticky annotation.",
                Open = true,
                Icon = TextIcon.Comment // typical sticky‑note icon
            };

            // Add the annotation to the page
            page.Annotations.Add(sticky);

            // Retrieve the annotation we just added and output its data
            if (page.Annotations.Count > 0 && page.Annotations[1] is TextAnnotation retrieved)
            {
                Console.WriteLine($"Annotation Title: {retrieved.Title}");
                Console.WriteLine($"Annotation Contents: {retrieved.Contents}");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with sticky annotation to '{outputPath}'.");
    }
}