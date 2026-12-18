// Extract PDF Attachments Using FileSpecification.Name
//
// Shows how to iterate over a PDF's embedded files, obtain each attachment's original name via
// FileSpecification.Name, and save the attachment content to disk.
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
        const string outputDir = "Attachments";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            using (Document doc = new Document(inputPdf))
            {
                // Iterate over each embedded file (attachment)
                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    // Retrieve the original file name of the attachment
                    string attachmentName = fileSpec.Name;

                    // Build the full path for saving the attachment
                    string savePath = Path.Combine(outputDir, attachmentName);

                    // Ensure the content stream is positioned at the start
                    if (fileSpec.Contents.CanSeek)
                        fileSpec.Contents.Position = 0;

                    // Write the attachment's content stream to disk
                    using (FileStream outStream = new FileStream(savePath, FileMode.Create, FileAccess.Write))
                    {
                        fileSpec.Contents.CopyTo(outStream);
                    }

                    Console.WriteLine($"Saved attachment: {savePath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
