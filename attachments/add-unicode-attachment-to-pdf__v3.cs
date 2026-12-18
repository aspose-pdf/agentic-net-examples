// Add Unicode-Named Attachment to PDF and Verify
//
// Demonstrates how to embed a file with a Unicode name into a PDF using Aspose.Pdf, save the
// document, and then read back the attachment to confirm the Unicode name is preserved.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "unicode_attachment.pdf";
        const string attachmentPath = "sample.txt";

        // Ensure the attachment file exists
        if (!File.Exists(attachmentPath))
        {
            File.WriteAllText(attachmentPath, "Sample attachment content");
        }

        // Create a new PDF and add an attachment with a Unicode name
        using (Document doc = new Document())
        {
            // Add a blank page (optional, ensures the PDF has at least one page)
            doc.Pages.Add();

            // Create a FileSpecification for the attachment
            // Use the file name (without path) for the Name property
            FileSpecification fileSpec = new FileSpecification(Path.GetFileName(attachmentPath));
            // Provide the actual file data via a stream
            fileSpec.Contents = new MemoryStream(File.ReadAllBytes(attachmentPath));
            // Set a Unicode name (e.g., Japanese characters)
            fileSpec.UnicodeName = "サンプル.txt";

            // Add the attachment to the PDF using the EmbeddedFiles collection
            doc.EmbeddedFiles.Add(fileSpec);

            // Save the PDF
            doc.Save(pdfPath);
        }

        // Load the PDF and extract the attachment name to verify Unicode handling
        using (Document loadedDoc = new Document(pdfPath))
        {
            if (loadedDoc.EmbeddedFiles != null && loadedDoc.EmbeddedFiles.Count > 0)
            {
                // EmbeddedFiles collection is 1‑based
                FileSpecification attachedFile = loadedDoc.EmbeddedFiles[1];

                // Name property reflects the original file name (ASCII)
                Console.WriteLine("Attachment Name: " + attachedFile.Name);

                // UnicodeName property should reflect the Unicode name set earlier
                Console.WriteLine("Attachment UnicodeName: " + attachedFile.UnicodeName);
            }
            else
            {
                Console.WriteLine("No attachments found in the PDF.");
            }
        }
    }
}
