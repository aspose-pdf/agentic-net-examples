// Add Attachment and Comment Annotation to PDF
//
// Shows how to embed an external file as an attachment and place a text comment annotation on a PDF
// page using Aspose.Pdf, then save the modified document.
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
        const string attachmentPath = "attachment.txt";
        const string outputPath = "documented.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePath}");
            return;
        }
        if (!File.Exists(attachmentPath))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachmentPath}");
            return;
        }

        try
        {
            using (Document pdf = new Document(sourcePath))
            {
                // Embed the external file using the EmbeddedFiles collection.
                var fileSpec = new FileSpecification(Path.GetFileName(attachmentPath), "Sample attachment");
                fileSpec.Contents = new MemoryStream(File.ReadAllBytes(attachmentPath));
                pdf.EmbeddedFiles.Add(fileSpec);

                // Add a comment (text) annotation on page 1.
                Page page = pdf.Pages[1];
                var rect = new Aspose.Pdf.Rectangle(100, 500, 200, 550);
                var comment = new TextAnnotation(page, rect)
                {
                    Title = "Comment",
                    Contents = "This is a comment annotation."
                };
                page.Annotations.Add(comment);

                // Save the modified PDF.
                pdf.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with attachment and comment: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
