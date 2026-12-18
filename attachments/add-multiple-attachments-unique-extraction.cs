// Add Multiple Identical Attachments and Extract with Unique Names
//
// Demonstrates how to embed the same file multiple times in a PDF using Aspose.Pdf and then extract
// each attachment, saving them with distinct generated filenames.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePdf = "source.pdf";          // existing PDF (or will be created)
        const string attachmentFile = "sample.txt";     // file to attach multiple times
        const string outputDir = "ExtractedAttachments"; // folder for extracted files

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Ensure the attachment file exists – create a simple placeholder if it does not
        if (!File.Exists(attachmentFile))
        {
            File.WriteAllText(attachmentFile, "This is a sample attachment file used for testing.");
        }

        // Load the PDF if it exists; otherwise create a minimal PDF
        using (Document doc = File.Exists(sourcePdf) ? new Document(sourcePdf) : CreateEmptyPdf())
        {
            // Add the same file as an embedded file three times
            for (int i = 0; i < 3; i++)
            {
                // Use the constructor that loads the file content automatically
                var fileSpec = new FileSpecification(attachmentFile, Path.GetFileName(attachmentFile));
                doc.EmbeddedFiles.Add(fileSpec);
            }

            // Save the PDF that now contains the embedded files
            const string attachedPdf = "with_attachments.pdf";
            doc.Save(attachedPdf);

            // Extract each embedded file, giving each a distinct generated name
            int counter = 1;
            foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
            {
                // Guard against a null content stream (should not happen with the corrected constructor)
                if (fileSpec?.Contents == null)
                {
                    Console.WriteLine($"Embedded file #{counter} has no content – skipping.");
                    counter++;
                    continue;
                }

                // Original embedded file name (identical for all in this example)
                string originalName = fileSpec.Name; // e.g., "sample.txt"
                string ext = Path.GetExtension(originalName);
                string baseName = Path.GetFileNameWithoutExtension(originalName);

                // Generate a unique file name, e.g., sample_1.txt, sample_2.txt, ...
                string uniqueName = $"{baseName}_{counter}{ext}";
                string outputPath = Path.Combine(outputDir, uniqueName);

                // Ensure the content stream is positioned at the beginning
                if (fileSpec.Contents.CanSeek)
                    fileSpec.Contents.Position = 0;

                // Write the embedded content to disk
                using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    fileSpec.Contents.CopyTo(outStream);
                }

                Console.WriteLine($"Extracted embedded file #{counter} to '{outputPath}'");
                counter++;
            }
        }
    }

    // Helper method to create a minimal PDF when no source file is present
    private static Document CreateEmptyPdf()
    {
        Document doc = new Document();
        doc.Pages.Add(); // add a blank page
        return doc;
    }
}
