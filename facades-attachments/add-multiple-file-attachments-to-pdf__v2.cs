// Add Multiple File Attachments to a PDF
//
// Shows how to load a PDF, embed several external files as attachments, and save the updated
// document using Aspose.Pdf.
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
        const string outputPdfPath = "output_with_attachments.pdf";

        // Files to attach – adjust paths as needed
        string[] attachmentFiles = { "attachment1.txt", "attachment2.jpg", "attachment3.docx" };

        // Verify input PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Verify each attachment exists before proceeding
        foreach (string file in attachmentFiles)
        {
            if (!File.Exists(file))
            {
                Console.Error.WriteLine($"Attachment file not found: {file}");
                return;
            }
        }

        try
        {
            // Load the PDF using the high‑level Document API (PdfContentEditor does not support attachments)
            Document pdf = new Document(inputPdfPath);

            // Add each file as an embedded attachment
            foreach (string file in attachmentFiles)
            {
                var fileSpec = new FileSpecification(
                    Path.GetFileName(file),
                    $"Attached file: {Path.GetFileName(file)}")
                {
                    // Store the file bytes in a memory stream
                    Contents = new MemoryStream(File.ReadAllBytes(file))
                };

                pdf.EmbeddedFiles.Add(fileSpec);
            }

            // Save the modified PDF with attachments
            pdf.Save(outputPdfPath);

            Console.WriteLine($"PDF saved with attachments: {outputPdfPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
