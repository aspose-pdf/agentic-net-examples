// Add File Attachment to PDF from Stream
//
// Shows how to load a PDF, create a file attachment from a stream with a custom name and
// description, add it to the document's EmbeddedFiles collection, and save the updated PDF.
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
        const string attachmentFilePath = "attachment.txt"; // source file for the attachment
        const string attachmentName = "MyAttachment.txt";   // name that will appear in the PDF
        const string attachmentDescription = "This is an attached text file.";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(attachmentFilePath))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachmentFilePath}");
            return;
        }

        // Load the PDF document
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Open the attachment file as a stream
            using (FileStream attStream = File.OpenRead(attachmentFilePath))
            {
                // Create a FileSpecification from the stream with the desired name
                var fileSpec = new FileSpecification(attStream, attachmentName);
                // Set the description that will be shown in the PDF viewer
                fileSpec.Description = attachmentDescription;
                // Add the attachment to the document via the EmbeddedFiles collection
                pdfDoc.EmbeddedFiles.Add(fileSpec);
            }

            // Save the modified PDF
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with attachment to '{outputPdfPath}'.");
    }
}
