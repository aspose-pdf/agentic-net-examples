// Add Comment Annotation to PDF
//
// Shows how to load a PDF, create a text (comment) annotation on the first page, and save the
// updated document.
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
        const string sourcePath = "source.pdf";
        const string outputPath = "commented.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the source PDF document
        using (Document doc = new Document(sourcePath))
        {
            // Define the rectangle for the comment annotation (coordinates in points)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 700, 200, 750);

            // Create a text (comment) annotation on the first page
            TextAnnotation comment = new TextAnnotation(doc.Pages[1], rect)
            {
                Title = "Review",
                Contents = "Please check this section.",
                Open = true,
                Icon = TextIcon.Comment
            };

            // Add the annotation to the page
            doc.Pages[1].Annotations.Add(comment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Comment annotation added and saved to '{outputPath}'.");
    }
}
