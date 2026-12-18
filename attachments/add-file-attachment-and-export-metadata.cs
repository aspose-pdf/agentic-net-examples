// Add File Attachment to PDF and Export Attachment Metadata to CSV
//
// The example opens an existing PDF, embeds a file as an attachment using Aspose.Pdf, then reads
// the embedded file's metadata and writes it to a CSV file.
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
        const string attachmentPath = "attachment.txt";
        const string outputPdfPath = "output_with_attachment.pdf";
        const string csvOutputPath = "attachments_metadata.csv";

        // Verify required files exist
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

        // Open the PDF, add the file attachment, and save the updated PDF
        using (Document doc = new Document(inputPdfPath))
        {
            // Create a FileSpecification for the attachment
            var fileSpec = new FileSpecification(attachmentPath, "Embedded attachment");
            // Optionally set modification date (or any other params)
            fileSpec.Params.ModDate = DateTime.UtcNow;

            // Add the specification to the EmbeddedFiles collection
            doc.EmbeddedFiles.Add(fileSpec);

            // Save the PDF with the new attachment
            doc.Save(outputPdfPath);
        }

        // Re‑open the PDF to read attachment metadata and export to CSV
        using (Document doc = new Document(outputPdfPath))
        using (var csvWriter = new StreamWriter(csvOutputPath, false))
        {
            // Write CSV header
            csvWriter.WriteLine("Name,Description,CreationDate,ModificationDate,Size");

            // Iterate over all embedded files (FileSpecification objects)
            foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
            {
                string name = fileSpec.Name ?? string.Empty;
                string description = fileSpec.Description ?? string.Empty;
                string creationDate = FormatDate(fileSpec.Params?.CreationDate);
                string modificationDate = FormatDate(fileSpec.Params?.ModDate);
                long size = fileSpec.Params?.Size ?? 0;

                // Escape commas in text fields
                description = description.Replace(",", ";");

                csvWriter.WriteLine($"{name},{description},{creationDate},{modificationDate},{size}");
            }
        }

        Console.WriteLine($"Attachment added and PDF saved to '{outputPdfPath}'.");
        Console.WriteLine($"Metadata exported to CSV at '{csvOutputPath}'.");
    }

    /// <summary>
    /// Formats a DateTime value to ISO‑8601 string if the value is valid.
    /// Aspose.Pdf returns a non‑nullable DateTime, but the default value (DateTime.MinValue)
    /// indicates that the date is not set. This helper returns an empty string for such cases.
    /// </summary>
    private static string FormatDate(DateTime? date)
    {
        if (!date.HasValue)
            return string.Empty;
        // Aspose may return DateTime.MinValue when the date is not present.
        if (date.Value == DateTime.MinValue)
            return string.Empty;
        return date.Value.ToString("o"); // ISO‑8601 format
    }
}
