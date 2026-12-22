// Add File Attachment to PDF and Verify Embedded Files
//
// Demonstrates how to bind a PDF to PdfContentEditor, add a file attachment via the EmbeddedFiles
// collection, enumerate the embedded files to confirm the addition, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string attachment = "sample.txt";
        const string outputPdf  = "output_with_attachment.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(attachment))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachment}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPdf))
            {
                // Bind the document to PdfContentEditor (editor itself does not provide attachment APIs)
                PdfContentEditor editor = new PdfContentEditor();
                editor.BindPdf(doc);

                // Create a FileSpecification for the attachment and add it to the document's EmbeddedFiles collection
                FileSpecification fileSpec = new FileSpecification(attachment, Path.GetFileName(attachment));
                // Set modification date (optional, for PDF/A compliance)
                fileSpec.Params.ModDate = DateTime.UtcNow;

                doc.EmbeddedFiles.Add(fileSpec);

                // Enumerate embedded files to verify the attachment was added
                Console.WriteLine("Embedded files in the PDF:");
                foreach (FileSpecification ef in doc.EmbeddedFiles)
                {
                    // Use the Name property – FileName does not exist
                    Console.WriteLine($"- {ef.Name}");
                }

                // Save the modified PDF (editor.Save works because it operates on the bound document)
                editor.Save(outputPdf);
            }

            Console.WriteLine($"PDF saved with attachment: {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
