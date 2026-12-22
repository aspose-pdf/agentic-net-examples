// Add Stream Attachments to PDF and List Embedded Files
//
// The example opens an existing PDF, embeds five text files as stream attachments, saves the
// document, and then enumerates the embedded files to display their name, description, and size.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_with_attachments.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Add five stream attachments using Document.EmbeddedFiles
            for (int i = 1; i <= 5; i++)
            {
                string attachmentName = $"attachment{i}.txt";
                string attachmentContent = $"This is the content of attachment {i}.";
                byte[] bytes = Encoding.UTF8.GetBytes(attachmentContent);

                var fileSpec = new FileSpecification(attachmentName, "Sample attachment")
                {
                    // The Contents property expects a stream containing the file data
                    Contents = new MemoryStream(bytes)
                };
                // Optional: set modification date
                fileSpec.Params.ModDate = DateTime.UtcNow;

                doc.EmbeddedFiles.Add(fileSpec);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        // Load the saved PDF to enumerate embedded files
        using (Document resultDoc = new Document(outputPath))
        {
            Console.WriteLine("Embedded files summary:");
            foreach (FileSpecification spec in resultDoc.EmbeddedFiles)
            {
                string description = string.IsNullOrEmpty(spec.Description) ? "(no description)" : spec.Description;
                long size;
                // Determine the size of the embedded stream
                using (var ms = new MemoryStream())
                {
                    spec.Contents.CopyTo(ms);
                    size = ms.Length;
                }
                Console.WriteLine($"- Name: {spec.Name}, Description: {description}, Size: {size} bytes");
            }
        }
    }
}
