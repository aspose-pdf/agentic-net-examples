// Extract PDF Attachments and Generate CSV Report
//
// Loads a PDF, iterates over its embedded files, determines each attachment's size, and writes a
// CSV file listing attachment names and sizes.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";          // PDF containing embedded files
        const string csvReportPath = "attachments_report.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF document. Embedded files are accessed via Document.EmbeddedFiles.
            using (var doc = new Document(inputPdfPath))
            {
                // Create CSV report
                using (var writer = new StreamWriter(csvReportPath, false))
                {
                    writer.WriteLine("AttachmentName,SizeBytes"); // header

                    // Iterate over all embedded files (FileSpecification objects)
                    foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                    {
                        // File name (fallback to empty string if null)
                        string name = fileSpec.Name ?? string.Empty;

                        // Determine the size of the embedded file
                        long size;
                        if (fileSpec.Contents != null && fileSpec.Contents.CanSeek)
                        {
                            // Stream supports seeking – we can read Length directly
                            size = fileSpec.Contents.Length;
                        }
                        else if (fileSpec.Contents != null)
                        {
                            // Stream does not support Length – copy to a MemoryStream first
                            using (var ms = new MemoryStream())
                            {
                                fileSpec.Contents.CopyTo(ms);
                                size = ms.Length;
                            }
                        }
                        else
                        {
                            size = 0; // No content
                        }

                        // Escape double quotes for CSV safety and wrap the name in quotes
                        string safeName = name.Replace("\"", "\"\"");
                        writer.WriteLine($"\"{safeName}\",{size}");
                    }
                }

                Console.WriteLine($"CSV report generated at '{csvReportPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
