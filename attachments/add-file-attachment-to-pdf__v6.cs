// Add File Attachment to PDF using Aspose.Pdf
//
// Demonstrates loading a PDF, creating a FileSpecification for an external file, adding it to the
// document's EmbeddedFiles collection, and saving the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string attachmentPath = "attachment.txt";
        const string outputPdf = "output.pdf";
        const string description = "Sample attachment description";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(attachmentPath))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachmentPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Create a FileSpecification for the attachment, set its description
            var fileSpec = new FileSpecification(attachmentPath);
            fileSpec.Description = description;

            // Add the file specification to the EmbeddedFiles collection
            doc.EmbeddedFiles.Add(fileSpec);

            // Save the updated PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Attachment added and saved to '{outputPdf}'.");
    }
}
