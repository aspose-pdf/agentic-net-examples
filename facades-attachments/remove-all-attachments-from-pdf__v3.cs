// Remove All Attachments from PDF
//
// Shows how to load a PDF, iterate through its embedded file attachments, delete each one, and save
// the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "source.pdf";
        const string outputPath = "attachmentRemoved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document using the high‑level Document API.
        Document pdf = new Document(inputPath);

        // Remove all embedded file attachments, if any.
        if (pdf.EmbeddedFiles != null && pdf.EmbeddedFiles.Count > 0)
        {
            // The EmbeddedFileCollection is 1‑based and Delete(string name) expects the
            // attachment's name, not an index. Delete in reverse order to avoid shifting.
            for (int i = pdf.EmbeddedFiles.Count; i >= 1; i--)
            {
                string attachmentName = pdf.EmbeddedFiles[i].Name;
                pdf.EmbeddedFiles.Delete(attachmentName);
            }
        }

        // Save the resulting PDF.
        pdf.Save(outputPath);

        Console.WriteLine($"Attachments removed. Saved to '{outputPath}'.");
    }
}
