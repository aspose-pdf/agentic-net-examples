// Embed File with Special Characters in Description and Verify Integrity
//
// The example shows how to embed a file into a PDF using Aspose.Pdf, assign a description
// containing special characters, and then read it back to confirm the description is preserved.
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
        const string attachmentPath = "sample.txt";

        // Create a simple file to embed
        File.WriteAllText(attachmentPath, "Sample content for attachment.");

        // Description containing special characters
        const string description = "Description with special chars: äöüß € © ™ 😊";

        // Ensure a base PDF exists; create a minimal one if missing
        if (!File.Exists(inputPdf))
        {
            using (Document doc = new Document())
            {
                doc.Pages.Add(); // add a blank page
                doc.Save(inputPdf);
            }
        }

        // Load the PDF, add the FileSpecification, and save
        using (Document doc = new Document(inputPdf))
        {
            // Use the constructor that accepts the file path and description
            FileSpecification fileSpec = new FileSpecification(attachmentPath, description);
            // Set MIME type (property name is MIMEType, not MimeType)
            fileSpec.MIMEType = "text/plain";

            doc.EmbeddedFiles.Add(fileSpec);
            doc.Save(outputPdf);
        }

        // Reload the PDF and verify the description integrity
        using (Document doc = new Document(outputPdf))
        {
            if (doc.EmbeddedFiles.Count > 0)
            {
                // Collections in Aspose.Pdf are 1‑based
                FileSpecification extracted = doc.EmbeddedFiles[1];
                Console.WriteLine("Extracted Description:");
                Console.WriteLine(extracted.Description);
                bool integrityOk = extracted.Description == description;
                Console.WriteLine("Description integrity: " + (integrityOk ? "OK" : "MISMATCH"));
            }
            else
            {
                Console.WriteLine("No embedded files found.");
            }
        }
    }
}
