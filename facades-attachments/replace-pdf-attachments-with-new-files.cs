// Remove Existing Attachments and Add New File Attachments to PDF
//
// The example loads a PDF, deletes all embedded file attachments, adds three new file attachments,
// and saves the updated document.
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
        const string outputPdfPath = "output.pdf";

        const string attachFile1 = "attachment1.txt";
        const string attachFile2 = "attachment2.jpg";
        const string attachFile3 = "attachment3.docx";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(attachFile1) || !File.Exists(attachFile2) || !File.Exists(attachFile3))
        {
            Console.Error.WriteLine("One or more attachment files are missing.");
            return;
        }

        // Load the PDF document
        Document pdf = new Document(inputPdfPath);

        // Delete all existing embedded files (attachments)
        DeleteAllEmbeddedFiles(pdf);

        // Helper to add a file attachment
        void AddAttachment(string filePath)
        {
            var fileSpec = new FileSpecification(Path.GetFileName(filePath), "Attachment")
            {
                Contents = new MemoryStream(File.ReadAllBytes(filePath))
            };
            pdf.EmbeddedFiles.Add(fileSpec);
        }

        // Add the three new attachments
        AddAttachment(attachFile1);
        AddAttachment(attachFile2);
        AddAttachment(attachFile3);

        // Save the modified PDF
        pdf.Save(outputPdfPath);
        Console.WriteLine($"PDF saved with new attachments to '{outputPdfPath}'.");
    }

    // Removes every embedded file from the document using the supported API
    private static void DeleteAllEmbeddedFiles(Document doc)
    {
        if (doc.EmbeddedFiles != null && doc.EmbeddedFiles.Count > 0)
        {
            // EmbeddedFileCollection uses 1‑based indexing; iterate backwards to avoid index shift
            for (int i = doc.EmbeddedFiles.Count; i >= 1; i--)
            {
                var fileSpec = doc.EmbeddedFiles[i];
                if (fileSpec != null && !string.IsNullOrEmpty(fileSpec.Name))
                {
                    doc.EmbeddedFiles.Delete(fileSpec.Name);
                }
            }
        }
    }
}