// Remove Existing Attachments and Add New Stream Attachments to PDF
//
// Demonstrates loading a PDF, clearing any embedded file attachments, and adding two new
// attachments from streams (text and binary) before saving the document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF document using the high‑level Document API
            Document pdf = new Document(inputPdf);

            // ---------- Remove any existing embedded files (attachments) ----------
            // EmbeddedFileCollection does not have a Clear() method. Use Delete(name) for each item.
            if (pdf.EmbeddedFiles != null && pdf.EmbeddedFiles.Count > 0)
            {
                for (int i = pdf.EmbeddedFiles.Count; i >= 1; i--) // 1‑based indexing
                {
                    FileSpecification spec = pdf.EmbeddedFiles[i];
                    if (spec != null && !string.IsNullOrEmpty(spec.Name))
                    {
                        pdf.EmbeddedFiles.Delete(spec.Name);
                    }
                }
            }

            // ---------- First attachment ----------
            const string attachFile1 = "attachment1.txt";
            if (File.Exists(attachFile1))
            {
                // Use the real file on disk
                var fileSpec = new FileSpecification(Path.GetFileName(attachFile1), "Attachment 1")
                {
                    Contents = new MemoryStream(File.ReadAllBytes(attachFile1))
                };
                pdf.EmbeddedFiles.Add(fileSpec);
            }
            else
            {
                // Fallback to in‑memory data
                byte[] data1 = Encoding.UTF8.GetBytes("Sample text attachment");
                var fileSpec = new FileSpecification("SampleText.txt", "Sample text attachment")
                {
                    Contents = new MemoryStream(data1)
                };
                pdf.EmbeddedFiles.Add(fileSpec);
            }

            // ---------- Second attachment (binary) ----------
            byte[] data2 = new byte[] { 0xDE, 0xAD, 0xBE, 0xEF };
            var fileSpec2 = new FileSpecification("BinaryData.bin", "Binary attachment")
            {
                Contents = new MemoryStream(data2)
            };
            pdf.EmbeddedFiles.Add(fileSpec2);

            // Save the modified PDF
            pdf.Save(outputPdf);
            Console.WriteLine($"PDF saved with attachments to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
