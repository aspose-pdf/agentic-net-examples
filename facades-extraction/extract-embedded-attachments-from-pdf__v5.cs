// Extract Embedded Attachments from PDF
//
// Shows how to load a PDF with Aspose.Pdf, enumerate its embedded files and save each attachment to
// a specified directory.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string attachmentsDir = "Attachments";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(attachmentsDir);

        try
        {
            // Load the PDF document using the high‑level Document API
            using (Document pdf = new Document(inputPdf))
            {
                var embedded = pdf.EmbeddedFiles;
                int attachmentCount = embedded.Count;
                Console.WriteLine($"Found {attachmentCount} attachment(s).");

                for (int i = 0; i < attachmentCount; i++)
                {
                    // Each entry is a FileSpecification representing an embedded file
                    FileSpecification spec = embedded[i];

                    // Use the original file name if present; otherwise generate a fallback name
                    string attachmentName = string.IsNullOrEmpty(spec.Name)
                        ? $"attachment_{i}"
                        : spec.Name;

                    string outputPath = Path.Combine(attachmentsDir, attachmentName);

                    // Save the attachment content to disk
                    using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        spec.Contents?.CopyTo(outStream);
                    }

                    Console.WriteLine($"Saved attachment: {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during extraction
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
