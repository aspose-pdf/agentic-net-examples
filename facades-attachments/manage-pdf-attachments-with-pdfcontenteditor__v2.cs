// Add and Remove File Attachments in a PDF
//
// Shows how to add file attachments to a PDF using Aspose.Pdf, then delete all embedded files and
// save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string attachment1 = "file1.txt";
        const string attachment2 = "file2.jpg";

        // Verify that the required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(attachment1))
        {
            Console.Error.WriteLine($"Attachment not found: {attachment1}");
            return;
        }
        if (!File.Exists(attachment2))
        {
            Console.Error.WriteLine($"Attachment not found: {attachment2}");
            return;
        }

        // Load the PDF document using the high‑level Document API (PdfContentEditor does not expose attachment methods)
        Document pdf = new Document(inputPdf);

        // ---------------------------------------------------------------------
        // 1. Add two file attachments to the PDF
        // ---------------------------------------------------------------------
        AddFileAttachment(pdf, attachment1);
        AddFileAttachment(pdf, attachment2);

        // ---------------------------------------------------------------------
        // 2. Delete all attachments that were just added (or any existing ones)
        // ---------------------------------------------------------------------
        // EmbeddedFileCollection does not provide a Clear() method. Use Delete() to remove all entries.
        pdf.EmbeddedFiles.Delete();

        // Save the modified PDF to a new file
        pdf.Save(outputPdf);

        Console.WriteLine($"Processed PDF saved to '{outputPdf}'.");
    }

    /// <summary>
    /// Helper that creates a FileSpecification from a file on disk and adds it to the document's EmbeddedFiles collection.
    /// </summary>
    private static void AddFileAttachment(Document pdf, string filePath)
    {
        // The file name that will appear inside the PDF attachment list
        string fileName = Path.GetFileName(filePath);

        // Read the file bytes once and keep them in a memory stream – this avoids locking the source file.
        using (var stream = new MemoryStream(File.ReadAllBytes(filePath)))
        {
            var fileSpec = new FileSpecification(fileName, $"Attachment: {fileName}")
            {
                // The actual file content
                Contents = stream
            };
            pdf.EmbeddedFiles.Add(fileSpec);
        }
    }
}
