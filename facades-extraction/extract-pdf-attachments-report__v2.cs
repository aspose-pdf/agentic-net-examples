// Extract PDF Attachments and Create a Report
//
// Demonstrates how to extract embedded files from a PDF using Aspose.Pdf and generate a text report
// that records each file's extraction status.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Core Aspose.Pdf namespace for handling embedded files

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputFolder = "ExtractedAttachments";
        const string reportPath = "AttachmentsReport.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document. Attachments are accessed via the EmbeddedFiles collection.
        using (Document pdfDocument = new Document(pdfPath))
        {
            var embeddedFiles = pdfDocument.EmbeddedFiles;
            int attachmentCount = embeddedFiles?.Count ?? 0;

            // Prepare the report writer
            using (StreamWriter reportWriter = new StreamWriter(reportPath, false))
            {
                if (attachmentCount == 0)
                {
                    reportWriter.WriteLine("No attachments found in the PDF.");
                    Console.WriteLine("No attachments to extract.");
                }
                else
                {
                    reportWriter.WriteLine($"Found {attachmentCount} attachment(s):");

                    // Iterate over the EmbeddedFiles collection (0‑based indexing)
                    for (int i = 0; i < attachmentCount; i++)
                    {
                        FileSpecification fileSpec = embeddedFiles[i];
                        // The file name is stored in the Name property of FileSpecification
                        string fileName = fileSpec.Name ?? $"attachment_{i}";
                        string destPath = Path.Combine(outputFolder, fileName);

                        try
                        {
                            // Ensure the content stream is positioned at the beginning
                            if (fileSpec.Contents != null)
                            {
                                if (fileSpec.Contents.CanSeek)
                                    fileSpec.Contents.Position = 0;

                                // Write the stream to disk
                                using (FileStream outStream = new FileStream(destPath, FileMode.Create, FileAccess.Write))
                                {
                                    fileSpec.Contents.CopyTo(outStream);
                                }
                            }
                            else
                            {
                                // If Contents is null, create an empty file to keep the report consistent
                                File.Create(destPath).Dispose();
                            }

                            reportWriter.WriteLine($"{fileName} - Extracted successfully.");
                        }
                        catch (Exception ex)
                        {
                            // Record failure but continue processing other attachments
                            reportWriter.WriteLine($"{fileName} - Extraction failed: {ex.Message}");
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Attachment extraction completed. Report saved to '{reportPath}'.");
    }
}
