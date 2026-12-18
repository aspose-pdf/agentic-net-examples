// Add File Attachment with Unicode Name to PDF
//
// Shows how to load an existing PDF, embed a file as an attachment with a Unicode name, read the
// UnicodeName property, and save the modified document.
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
        const string attachmentFilePath = "attachment.txt";
        const string outputPdfPath = "output.pdf";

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

        try
        {
            // Load the existing PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                // Create a FileSpecification representing the attachment
                var fileSpec = new FileSpecification(Path.GetFileName(attachmentFilePath), "Sample attachment")
                {
                    UnicodeName = "附件.txt",
                    // Embed the file data
                    Contents = new MemoryStream(File.ReadAllBytes(attachmentFilePath))
                };

                // Add the attachment to the PDF document via the EmbeddedFiles collection
                doc.EmbeddedFiles.Add(fileSpec);

                // Retrieve the just‑added attachment (EmbeddedFiles collection is 1‑based)
                FileSpecification addedSpec = doc.EmbeddedFiles[doc.EmbeddedFiles.Count];

                // Inspect the UnicodeName property
                Console.WriteLine($"UnicodeName of attachment: {addedSpec.UnicodeName}");

                // Save the modified PDF
                doc.Save(outputPdfPath);
            }

            Console.WriteLine($"PDF with attachment saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
