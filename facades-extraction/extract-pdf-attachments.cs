// Extract All Attachments from PDF
//
// Shows how to load a PDF with Aspose.Pdf, enumerate its embedded file attachments, and save each
// attachment to a folder while preserving the original file name and extension.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "ExtractedAttachments";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the PDF document
            using (Document pdfDocument = new Document(inputPdfPath))
            {
                // The EmbeddedFiles collection holds all file attachments as FileSpecification objects
                var attachments = pdfDocument.EmbeddedFiles;

                if (attachments == null || attachments.Count == 0)
                {
                    Console.WriteLine("No attachments found in the PDF.");
                    return;
                }

                foreach (FileSpecification fileSpec in attachments)
                {
                    // Preserve the original file name (including extension)
                    string safeName = string.IsNullOrEmpty(fileSpec.Name) ? "unnamed_attachment" : fileSpec.Name;
                    string outputPath = Path.Combine(outputFolder, safeName);

                    // Save the attachment to the output folder using its Contents stream
                    using (FileStream outStream = File.Create(outputPath))
                    using (Stream content = fileSpec.Contents)
                    {
                        content.CopyTo(outStream);
                    }
                }
            }

            Console.WriteLine($"All attachments have been extracted to '{outputFolder}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }
    }
}
