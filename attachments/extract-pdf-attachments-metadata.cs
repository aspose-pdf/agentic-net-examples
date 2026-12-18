// Extract PDF Attachments Metadata to JSON Report
//
// Opens a PDF, enumerates embedded file attachments, retrieves each attachment's name and size, and
// writes the information to a formatted JSON report.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string jsonReport = "attachments_report.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            var attachments = new List<AttachmentInfo>();

            // Retrieve embedded files (attachments) if any
            if (doc.EmbeddedFiles != null && doc.EmbeddedFiles.Count > 0)
            {
                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    string name = fileSpec.Name ?? "Unnamed";
                    long size = GetSpecificationSize(fileSpec);

                    attachments.Add(new AttachmentInfo { Name = name, Size = size });
                }
            }

            // Serialize the list to JSON with indentation
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(attachments, jsonOptions);

            // Write the JSON report to disk
            File.WriteAllText(jsonReport, json);
        }

        Console.WriteLine($"Attachment report written to '{jsonReport}'.");
    }

    // Helper to obtain the size of an embedded file specification
    private static long GetSpecificationSize(FileSpecification spec)
    {
        if (spec?.Contents == null)
            return 0;

        // If the underlying stream supports seeking, we can read Length directly
        if (spec.Contents.CanSeek)
        {
            long length = spec.Contents.Length;
            // Reset position to the beginning for potential further use
            spec.Contents.Position = 0;
            return length;
        }

        // Fallback: copy to a MemoryStream to determine length
        using (var ms = new MemoryStream())
        {
            spec.Contents.CopyTo(ms);
            // Reset original stream if possible
            if (spec.Contents.CanSeek)
                spec.Contents.Position = 0;
            return ms.Length;
        }
    }

    // DTO used for JSON serialization
    private class AttachmentInfo
    {
        public string Name { get; set; } = string.Empty;
        public long Size { get; set; }
    }
}
