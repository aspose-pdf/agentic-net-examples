// Count PDF Attachments and Generate Report
//
// Loads a PDF, enumerates its embedded file attachments, counts them, and writes the total number
// to a simple text report.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string reportPath = "attachment_report.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Access the collection of embedded files (attachments)
                var embeddedFiles = doc.EmbeddedFiles;
                int attachmentCount = embeddedFiles.Count;

                // Optional: iterate over each embedded file (e.g., to log names)
                foreach (var fileSpec in embeddedFiles)
                {
                    // fileSpec is a FileSpecification; its Name property holds the attachment name
                    // Console.WriteLine($"Attachment: {fileSpec.Name}");
                }

                // Write the total count to a simple text report
                File.WriteAllText(reportPath, $"Total attachments: {attachmentCount}");
                Console.WriteLine($"Report written to {reportPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}