// Extract Specific Embedded Attachment from PDF by Index
//
// Loads a PDF, validates the requested 1‑based attachment index, and extracts the selected embedded
// file to a specified folder.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";          // PDF containing attachments
        const string outputFolder = "ExtractedAttachments"; // Folder to store extracted files
        const int attachmentIndex = 1;                    // 1‑based index of the desired attachment

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Verify that the requested index is within range
            if (doc.EmbeddedFiles == null || doc.EmbeddedFiles.Count < attachmentIndex || attachmentIndex < 1)
            {
                Console.Error.WriteLine("Invalid attachment index or no embedded files present.");
                return;
            }

            // Access the attachment by its 1‑based index (EmbeddedFiles stores FileSpecification objects)
            FileSpecification fileSpec = doc.EmbeddedFiles[attachmentIndex];

            // Determine a safe file name for the extracted attachment
            string safeFileName = Path.GetFileName(fileSpec.Name);
            if (string.IsNullOrWhiteSpace(safeFileName))
                safeFileName = $"attachment_{attachmentIndex}";

            string outputPath = Path.Combine(outputFolder, safeFileName);

            // Save the attachment to disk using the Contents stream
            using (FileStream outStream = File.Create(outputPath))
            using (Stream content = fileSpec.Contents)
            {
                content?.CopyTo(outStream);
            }

            Console.WriteLine($"Attachment extracted to: {outputPath}");
        }
    }
}
