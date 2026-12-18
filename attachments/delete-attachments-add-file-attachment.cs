// Delete All Attachments and Add a New File Attachment to PDF
//
// Demonstrates how to load a PDF, remove all existing embedded file attachments, add a new file
// attachment, and save the updated document using Aspose.Pdf.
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
        const string attachmentPath = "newAttachment.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(attachmentPath))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachmentPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Delete all existing embedded file attachments.
            pdfDoc.EmbeddedFiles.Delete();

            // Add a new file attachment.
            // The FileSpecification constructor that takes a Stream and a file name is required.
            using (FileStream attachStream = File.OpenRead(attachmentPath))
            {
                var fileSpec = new FileSpecification(attachStream, Path.GetFileName(attachmentPath));
                pdfDoc.EmbeddedFiles.Add(fileSpec);
            }

            // Save the modified PDF.
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPdfPath}'.");
    }
}
