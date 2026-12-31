// Extract PDF Attachments and Save to Subfolders
//
// Shows how to bind a PDF with PdfExtractor, enumerate its embedded files via
// Document.EmbeddedFiles, create a subdirectory for each attachment, and write the attachment to
// disk.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Bind the PDF with PdfExtractor only if you need other extraction features later.
        // No attachment‑related APIs are available on PdfExtractor in recent versions.
        using (PdfExtractor extractor = new PdfExtractor())
        {
            extractor.BindPdf(pdfPath);
            // extractor.ExtractAttachment(); // not required and may not exist in current releases
        }

        // Load the PDF as a Document and work with its EmbeddedFiles collection.
        using (Document doc = new Document(pdfPath))
        {
            var embeddedFiles = doc.EmbeddedFiles;

            if (embeddedFiles == null || embeddedFiles.Count == 0)
            {
                Console.WriteLine("No embedded files found in the PDF.");
                return;
            }

            // Base folder for all attachment subdirectories.
            string baseFolder = Path.Combine(Path.GetDirectoryName(pdfPath) ?? string.Empty, "Attachments");
            Directory.CreateDirectory(baseFolder);

            foreach (FileSpecification fileSpec in embeddedFiles)
            {
                // The name of the embedded file as stored in the PDF.
                string attachmentName = fileSpec.Name;

                // Create a subdirectory named after the attachment (without extension).
                string subDirName = Path.GetFileNameWithoutExtension(attachmentName);
                string subDirPath = Path.Combine(baseFolder, subDirName);
                Directory.CreateDirectory(subDirPath);

                // Destination file path inside the subdirectory.
                string destFilePath = Path.Combine(subDirPath, attachmentName);

                // Write the embedded file's contents to disk.
                using (FileStream outStream = new FileStream(destFilePath, FileMode.Create, FileAccess.Write))
                {
                    if (fileSpec.Contents != null)
                    {
                        if (fileSpec.Contents.CanSeek)
                            fileSpec.Contents.Position = 0;
                        fileSpec.Contents.CopyTo(outStream);
                    }
                }

                Console.WriteLine($"Saved attachment '{attachmentName}' to '{destFilePath}'.");
            }
        }
    }
}
