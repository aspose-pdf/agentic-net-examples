// Add Attachments to PDF and Export Attachment List to CSV
//
// Demonstrates how to embed files into a PDF using Aspose.Pdf, enumerate the embedded attachments,
// and write each attachment's name, description, and size to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath   = "input.pdf";
        const string csvPath   = "attachments.csv";
        const string outputPdf = "output_with_attachments.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // ----- Add attachments (example files) -----
            // Adjust the file paths and descriptions as needed
            string attachFile1 = "file1.txt";
            string attachFile2 = "image.png";

            if (File.Exists(attachFile1))
            {
                var spec1 = new FileSpecification(attachFile1, "Sample text file");
                // Optional: set description explicitly (same as the second argument)
                spec1.Description = "Sample text file";
                doc.EmbeddedFiles.Add(spec1);
            }

            if (File.Exists(attachFile2))
            {
                var spec2 = new FileSpecification(attachFile2, "Sample image file");
                spec2.Description = "Sample image file";
                doc.EmbeddedFiles.Add(spec2);
            }

            // ----- Enumerate EmbeddedFiles and write CSV -----
            using (StreamWriter writer = new StreamWriter(csvPath))
            {
                // CSV header
                writer.WriteLine("FileName,Description,Size");

                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    // File name stored in the attachment
                    string fileName = fileSpec.Name ?? string.Empty;

                    // Description may be null; replace double quotes for CSV safety
                    string description = (fileSpec.Description ?? string.Empty).Replace("\"", "\"\"");

                    // Size of the embedded file (in bytes). Prefer Params.Size if available, otherwise fallback to stream length.
                    long size = 0;
                    if (fileSpec.Params != null && fileSpec.Params.Size > 0)
                    {
                        size = fileSpec.Params.Size;
                    }
                    else if (fileSpec.Contents != null)
                    {
                        // If the stream supports Length, use it; otherwise copy to a MemoryStream to determine size.
                        try
                        {
                            size = fileSpec.Contents.Length;
                        }
                        catch
                        {
                            using (var ms = new MemoryStream())
                            {
                                fileSpec.Contents.CopyTo(ms);
                                size = ms.Length;
                            }
                        }
                    }

                    // Write a CSV line; description is quoted to handle commas
                    writer.WriteLine($"{fileName},\"{description}\",{size}");
                }
            }

            // Save the PDF with the new attachments (optional)
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Attachment list written to '{csvPath}'.");
    }
}
