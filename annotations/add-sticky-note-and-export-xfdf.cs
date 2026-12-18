// Add Sticky Note Annotation and Export to XFDF
//
// Demonstrates loading a PDF, creating a sticky‑note (text) annotation on the first page, exporting
// all annotations to XFDF using a MemoryStream, and saving the modified PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a sticky note (text) annotation on the first page
            // Rectangle(left, bottom, right, top) – coordinates are in points
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 200, 600);
            // Note: TextAnnotation constructor requires the page (or document) as the first argument
            TextAnnotation sticky = new TextAnnotation(doc.Pages[1], rect)
            {
                // Set the visible text of the sticky note
                Contents = "This is a sticky annotation.",
                // Icon type for a sticky note
                Icon = TextIcon.Note,
                // Author name
                Title = "Author"
            };

            // Add the annotation to the page's annotation collection
            doc.Pages[1].Annotations.Add(sticky);

            // Export all annotations (including the sticky) to XFDF using a MemoryStream
            using (MemoryStream xfdfStream = new MemoryStream())
            {
                // ExportAnnotationsToXfdf writes XFDF to the provided stream
                doc.ExportAnnotationsToXfdf(xfdfStream);

                // Retrieve the XFDF content as a UTF‑8 string
                string xfdfContent = Encoding.UTF8.GetString(xfdfStream.ToArray());
                Console.WriteLine("Exported XFDF:");
                Console.WriteLine(xfdfContent);
            }

            // Save the modified PDF back to disk
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with sticky annotation to '{outputPath}'.");
    }
}
