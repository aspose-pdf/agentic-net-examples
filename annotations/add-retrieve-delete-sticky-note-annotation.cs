// Add, Retrieve, and Delete Sticky Note Annotation in PDF
//
// Demonstrates loading a PDF, adding a TextAnnotation (sticky note), reading its contents, removing
// it, and saving the updated document.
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

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Choose the first page (pages are 1‑based)
                Page page = doc.Pages[1];

                // Define the rectangle where the sticky note will appear
                // Fully qualified to avoid ambiguity with System.Drawing.Rectangle
                Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 700, 200, 750);

                // Create a TextAnnotation (sticky note) and set its properties
                TextAnnotation sticky = new TextAnnotation(page, rect)
                {
                    Title    = "Note Title",
                    Contents = "This is the sticky annotation content.",
                    Open     = true,                     // show the note open by default
                    Icon     = TextIcon.Comment          // typical sticky note icon
                };

                // Add the annotation to the page
                page.Annotations.Add(sticky);

                // Retrieve the annotation we just added (first annotation on the page)
                Annotation retrieved = page.Annotations[1]; // collection is 1‑based
                Console.WriteLine($"Retrieved annotation contents: {retrieved.Contents}");

                // Delete the annotation from the page
                page.Annotations.Delete(1); // remove the first annotation

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}