// Add Multiple Attachments to PDF using Aspose.Pdf
//
// Demonstrates opening an existing PDF, embedding three files from streams as attachments, and
// saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {inputPdfPath}");
            return;
        }

        // Prepare three attachment streams (replace with real data as needed)
        // Here we create simple in‑memory streams for demonstration.
        using (MemoryStream attachment1 = new MemoryStream())
        using (MemoryStream attachment2 = new MemoryStream())
        using (MemoryStream attachment3 = new MemoryStream())
        {
            // Example: write some text into each stream
            using (StreamWriter writer = new StreamWriter(attachment1, leaveOpen: true))
                writer.Write("First attachment content");
            attachment1.Position = 0;

            using (StreamWriter writer = new StreamWriter(attachment2, leaveOpen: true))
                writer.Write("Second attachment content");
            attachment2.Position = 0;

            using (StreamWriter writer = new StreamWriter(attachment3, leaveOpen: true))
                writer.Write("Third attachment content");
            attachment3.Position = 0;

            // Load the PDF using the high‑level Document API
            Document pdf = new Document(inputPdfPath);

            // Helper to add a stream as an embedded file
            void AddAttachment(string fileName, Stream dataStream)
            {
                var fileSpec = new FileSpecification(fileName, "Embedded attachment")
                {
                    // The Contents property accepts a Stream containing the file bytes
                    Contents = dataStream
                };
                pdf.EmbeddedFiles.Add(fileSpec);
            }

            // Add the three attachments
            AddAttachment("Attachment1.txt", attachment1);
            AddAttachment("Attachment2.txt", attachment2);
            AddAttachment("Attachment3.txt", attachment3);

            // Save the modified PDF with the new attachments
            pdf.Save(outputPdfPath);

            Console.WriteLine($"PDF saved with attachments to '{outputPdfPath}'.");
        }
    }
}
