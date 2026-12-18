// Remove Existing PDF Attachments and Add a New Stream Attachment
//
// The example loads a PDF, deletes all embedded file attachments, then adds a new attachment from a
// file stream and saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string newAttachmentPath = "newAttachment.bin";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(newAttachmentPath))
        {
            Console.Error.WriteLine($"Attachment file not found: {newAttachmentPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Remove all existing embedded files (attachments) if any.
            if (doc.EmbeddedFiles != null && doc.EmbeddedFiles.Count > 0)
            {
                doc.EmbeddedFiles.Delete(); // deletes all attachments
            }

            // Add a new attachment from a file stream.
            using (FileStream attStream = File.OpenRead(newAttachmentPath))
            {
                // Create a FileSpecification using the stream and the file name.
                var fileSpec = new FileSpecification(attStream, Path.GetFileName(newAttachmentPath));
                doc.EmbeddedFiles.Add(fileSpec);
            }

            // Save the modified PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with new attachment to '{outputPdfPath}'.");
    }
}
