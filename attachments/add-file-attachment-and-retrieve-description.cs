// Add File Attachment to PDF and Extract Its Description
//
// Demonstrates how to embed a file into a PDF using Aspose.Pdf, retrieve the attachment's
// description via the EmbeddedFiles collection, and save that description to an external text file.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string inputPdfPath = "input.pdf";
        const string attachmentFilePath = "attachment.txt";
        const string outputPdfPath = "output_with_attachment.pdf";
        const string descriptionOutPath = "attachment_description.txt";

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

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Create a file specification for the attachment
            var fileSpec = new FileSpecification(Path.GetFileName(attachmentFilePath))
            {
                Description = "Sample attachment added by Aspose.Pdf",
                // Embed the file content via a memory stream
                Contents = new MemoryStream(File.ReadAllBytes(attachmentFilePath))
            };

            // Add the attachment to the document using the EmbeddedFiles collection
            doc.EmbeddedFiles.Add(fileSpec);

            // Save the modified PDF
            doc.Save(outputPdfPath);

            // Retrieve the description via the EmbeddedFiles collection
            foreach (FileSpecification embedded in doc.EmbeddedFiles)
            {
                // Write the description to an external text file (first embedded file only)
                File.WriteAllText(descriptionOutPath, embedded.Description ?? string.Empty);
                break;
            }
        }

        Console.WriteLine($"Attachment added and saved to '{outputPdfPath}'.");
        Console.WriteLine($"Description extracted to '{descriptionOutPath}'.");
    }
}
