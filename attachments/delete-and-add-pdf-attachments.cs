// Remove Existing Attachments and Add New File Attachments to PDF
//
// Loads a PDF, deletes all embedded file attachments, adds three new attachments each with a unique
// description, and saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Remove all existing attachments – EmbeddedFileCollection has no Clear() method.
            if (doc.EmbeddedFiles != null && doc.EmbeddedFiles.Count > 0)
            {
                for (int i = doc.EmbeddedFiles.Count; i >= 1; i--)
                {
                    var fileSpec = doc.EmbeddedFiles[i];
                    if (fileSpec != null && !string.IsNullOrEmpty(fileSpec.Name))
                    {
                        doc.EmbeddedFiles.Delete(fileSpec.Name);
                    }
                }
            }

            // Add first attachment with a unique description
            var attachment1 = new FileSpecification("attachment1.txt")
            {
                Description = "First attachment description"
            };
            doc.EmbeddedFiles.Add(attachment1);

            // Add second attachment with a unique description
            var attachment2 = new FileSpecification("attachment2.jpg")
            {
                Description = "Second attachment description"
            };
            doc.EmbeddedFiles.Add(attachment2);

            // Add third attachment with a unique description
            var attachment3 = new FileSpecification("attachment3.pdf")
            {
                Description = "Third attachment description"
            };
            doc.EmbeddedFiles.Add(attachment3);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with new attachments to '{outputPath}'.");
    }
}
