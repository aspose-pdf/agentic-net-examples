// Remove All PDF Attachments and Add a New File Attachment
//
// The example loads a PDF, deletes every existing embedded file (attachment), adds a new file as an
// attachment, and saves the updated document.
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
        const string newAttachmentPath = "newfile.txt";

        // Verify required files exist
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Remove all existing embedded files (attachments)
            if (doc.EmbeddedFiles != null && doc.EmbeddedFiles.Count > 0)
            {
                // EmbeddedFileCollection uses 1‑based indexing; delete by name
                for (int i = doc.EmbeddedFiles.Count; i >= 1; i--)
                {
                    FileSpecification spec = doc.EmbeddedFiles[i];
                    if (spec != null && !string.IsNullOrEmpty(spec.Name))
                    {
                        doc.EmbeddedFiles.Delete(spec.Name);
                    }
                }
            }

            // Add a new file attachment using EmbeddedFiles collection
            var fileSpec = new FileSpecification(Path.GetFileName(newAttachmentPath), "New attachment added by code");
            fileSpec.Contents = new MemoryStream(File.ReadAllBytes(newAttachmentPath));
            doc.EmbeddedFiles.Add(fileSpec);

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPdfPath}'.");
    }
}
