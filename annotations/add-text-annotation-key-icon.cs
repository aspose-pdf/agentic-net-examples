// Add Text Annotation with Key Icon to PDF
//
// Shows how to create a TextAnnotation, set its Open property to false and use the Key icon, add it
// to a page, and save the PDF.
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
        const string outputPath = "annotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Define the annotation rectangle (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a TextAnnotation, set properties, and add it to the page
            TextAnnotation annotation = new TextAnnotation(page, rect)
            {
                Title    = "Key Annotation",
                Contents = "This annotation uses the Key icon.",
                Open     = false,          // Do not open automatically
                Icon     = TextIcon.Key    // Use the Key icon
            };

            page.Annotations.Add(annotation);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with annotation to '{outputPath}'.");
    }
}