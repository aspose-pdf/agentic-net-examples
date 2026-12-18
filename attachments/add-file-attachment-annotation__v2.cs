// Add File Attachment with Long Description to PDF
//
// Shows how to open an existing PDF, create a FileSpecification with an extensive description,
// embed it in the document's attachment collection, and save the PDF while preserving the
// attachment.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output_with_attachment.pdf";
        const string attachmentPath = "attachment.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(attachmentPath))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachmentPath}");
            return;
        }

        // Open the existing PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Long description for the attachment.
            string longDescription = "This is a very long description intended to demonstrate how to embed a file " +
                                      "with extensive metadata into a PDF document using Aspose.Pdf for .NET. " +
                                      "The description can contain multiple sentences, line breaks, or any other " +
                                      "information that helps the end‑user understand the purpose of the attached file.";

            // Create a FileSpecification for the attachment. The constructor takes the file path and the description.
            var fileSpec = new FileSpecification(attachmentPath, longDescription);

            // Optionally set the modification date (UTC now).
            fileSpec.Params.ModDate = DateTime.UtcNow;

            // Add the file specification to the document's embedded files collection.
            doc.EmbeddedFiles.Add(fileSpec);

            // Save the PDF. The attachment is preserved in the output file.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with attachment: {outputPdfPath}");
    }
}
