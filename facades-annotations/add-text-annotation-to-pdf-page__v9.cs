// Add Blue Text Annotation to PDF Page 6
//
// Demonstrates loading a PDF with Aspose.Pdf, creating a blue TextAnnotation on page 6, setting its
// subject, and saving the modified document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Ensure page 6 exists
        if (doc.Pages.Count < 6)
        {
            Console.Error.WriteLine("The document has fewer than 6 pages.");
            return;
        }

        // Define the annotation rectangle (coordinates are in points)
        Rectangle rect = new Rectangle(100, 500, 200, 550);

        // Create a TextAnnotation on page 6
        Page page = doc.Pages[6];
        TextAnnotation textAnno = new TextAnnotation(page, rect)
        {
            Subject = "Note",
            Color   = Color.Blue
        };

        // Add the annotation to page 6
        page.Annotations.Add(textAnno);

        // Save the modified PDF
        doc.Save(outputPath);

        Console.WriteLine($"PDF saved with annotation to '{outputPath}'.");
    }
}