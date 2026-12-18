// Add Unicode Attachment to PDF and Verify Name Preservation
//
// Demonstrates how to attach a file with a Unicode filename to a PDF using Aspose.Pdf, save the
// document, and then read back the attachment to confirm the name is preserved.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";

        // Ensure a source PDF exists (create a simple one if missing)
        if (!File.Exists(inputPdfPath))
        {
            using (Document doc = new Document())
            {
                doc.Pages.Add(); // add a blank page
                doc.Save(inputPdfPath);
            }
        }

        // Create a temporary file with a Unicode name to attach
        string unicodeFileName = "测试文档.txt";
        string attachmentPath = Path.Combine(Path.GetTempPath(), unicodeFileName);
        File.WriteAllText(attachmentPath, "This is a test file with a Unicode name.");

        // Load the PDF, add the attachment (via EmbeddedFiles), and save
        using (Document doc = new Document(inputPdfPath))
        {
            // Create a FileSpecification for the attachment
            var fileSpec = new FileSpecification(unicodeFileName);
            // Load the file bytes into a MemoryStream and assign to Contents
            fileSpec.Contents = new MemoryStream(File.ReadAllBytes(attachmentPath));
            // Add to the EmbeddedFiles collection (Attachments property does not exist)
            doc.EmbeddedFiles.Add(fileSpec);

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        // Reload the saved PDF and verify the attachment name
        using (Document doc = new Document(outputPdfPath))
        {
            bool namePreserved = false;
            foreach (FileSpecification fs in doc.EmbeddedFiles)
            {
                // FileSpecification.Name returns the original file name (Unicode preserved)
                if (fs.Name == unicodeFileName)
                {
                    namePreserved = true;
                    Console.WriteLine($"Attachment name preserved: {fs.Name}");
                    break;
                }
            }

            if (!namePreserved)
            {
                Console.WriteLine("Unicode attachment name was not preserved.");
            }
        }

        // Clean up temporary attachment file
        if (File.Exists(attachmentPath))
        {
            File.Delete(attachmentPath);
        }
    }
}
