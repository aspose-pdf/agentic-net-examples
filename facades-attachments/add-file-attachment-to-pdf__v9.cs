// Add File Attachment to PDF using Aspose.Pdf
//
// Shows how to load a PDF, create a file specification with a description, embed the file as an
// attachment, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string attachmentFile = "attachment.txt";
        const string outputPdf = "output.pdf";
        const string description = "Sample attachment description";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(attachmentFile))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachmentFile}");
            return;
        }

        try
        {
            // Load the PDF document
            Document pdf = new Document(inputPdf);

            // Create a file specification for the attachment
            var fileSpec = new FileSpecification(Path.GetFileName(attachmentFile), description)
            {
                Contents = new MemoryStream(File.ReadAllBytes(attachmentFile))
            };

            // Add the attachment to the PDF
            pdf.EmbeddedFiles.Add(fileSpec);

            // Save the updated PDF
            pdf.Save(outputPdf);

            Console.WriteLine($"Attachment added and saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
