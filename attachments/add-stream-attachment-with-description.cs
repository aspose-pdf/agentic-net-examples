// Add Stream Attachment to PDF and Save Its Description
//
// Shows how to load a PDF, embed a file as a stream attachment with a description, save the updated
// PDF, and write the attachment description to a text file.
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
        const string attachmentFilePath = "attachment.bin";
        const string outputPdfPath = "output_with_attachment.pdf";
        const string descriptionOutputPath = "attachment_description.txt";

        // Verify required files exist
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Create a FileSpecification for the attachment
            const string attachmentDescription = "Sample attachment added via Aspose.Pdf";
            var fileSpec = new FileSpecification(Path.GetFileName(attachmentFilePath))
            {
                Description = attachmentDescription,
                // Load the file data into a memory stream and assign it to Contents
                Contents = new MemoryStream(File.ReadAllBytes(attachmentFilePath))
            };

            // Add the file specification to the EmbeddedFiles collection
            pdfDoc.EmbeddedFiles.Add(fileSpec);

            // Save the modified PDF (includes the new attachment)
            pdfDoc.Save(outputPdfPath);

            // Retrieve the description of the added attachment (EmbeddedFiles collection is 0‑based)
            if (pdfDoc.EmbeddedFiles != null && pdfDoc.EmbeddedFiles.Count > 0)
            {
                string savedDescription = pdfDoc.EmbeddedFiles[0].Description;
                // Write the description to a plain text file
                File.WriteAllText(descriptionOutputPath, savedDescription);
            }
        }

        Console.WriteLine("Attachment added and description saved successfully.");
    }
}
