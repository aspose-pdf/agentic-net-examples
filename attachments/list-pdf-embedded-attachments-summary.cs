// List PDF Attachments and Write Size Summary
//
// The example opens a PDF using Aspose.Pdf, enumerates its embedded file attachments, calculates
// each attachment's size and the total size, and writes a summary report to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string summaryPath = "attachments_summary.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Ensure the Document is disposed properly
        using (Document doc = new Document(pdfPath))
        {
            // Access the collection of embedded files (attachments)
            var embeddedFiles = doc.EmbeddedFiles;

            var sb = new StringBuilder();
            sb.AppendLine($"PDF: {Path.GetFileName(pdfPath)}");
            sb.AppendLine($"Total attachments: {embeddedFiles.Count}");

            long totalSize = 0;

            // Enumerate each embedded file using FileSpecification
            foreach (FileSpecification fileSpec in embeddedFiles)
            {
                long size = 0;
                if (fileSpec.Contents != null && fileSpec.Contents.CanSeek)
                {
                    size = fileSpec.Contents.Length;
                }
                else if (fileSpec.Contents != null)
                {
                    // Fallback: copy to a MemoryStream to determine length
                    using (var ms = new MemoryStream())
                    {
                        fileSpec.Contents.CopyTo(ms);
                        size = ms.Length;
                        // Reset position if possible for further use
                        if (fileSpec.Contents.CanSeek)
                            fileSpec.Contents.Position = 0;
                    }
                }

                totalSize += size;
                sb.AppendLine($"{fileSpec.Name} - {size} bytes");
            }

            sb.AppendLine($"Total size: {totalSize} bytes");

            // Write the summary to a text file
            File.WriteAllText(summaryPath, sb.ToString());

            Console.WriteLine($"Attachment summary written to '{summaryPath}'.");
        }
    }
}
