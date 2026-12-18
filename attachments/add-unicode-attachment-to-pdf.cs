// Add Unicode Attachment to PDF
//
// Shows how to embed a file with a Unicode filename into a PDF using Aspose.Pdf's FileSpecification
// and save the updated document.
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
        const string outputPdf = "output.pdf";
        const string attachmentPath = "attachment.txt";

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

        // Unicode file name that will appear in the PDF attachment list
        const string unicodeFileName = "示例附件.txt";

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Create a FileSpecification for the attachment
            var fileSpec = new FileSpecification(attachmentPath)
            {
                // Optional description of the attachment
                Description = "Sample attachment with Unicode name"
            };

            // Set the Unicode name displayed in PDF viewers
            fileSpec.Name = unicodeFileName;

            // Load the file data into the specification
            fileSpec.Contents = new MemoryStream(File.ReadAllBytes(attachmentPath));

            // Add the attachment to the document's embedded files collection
            doc.EmbeddedFiles.Add(fileSpec);

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Attachment added and PDF saved to '{outputPdf}'.");
    }
}
