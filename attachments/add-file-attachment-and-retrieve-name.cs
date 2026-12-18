// Add Embedded File Attachment and Retrieve Its Name from PDF
//
// Demonstrates loading a PDF, embedding a file as an attachment with a description, retrieving the
// attachment's stored name via the EmbeddedFiles collection, and saving both the modified PDF and
// the name to disk.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string attachmentPath = "sample.txt";
        const string outputPdfPath  = "output.pdf";
        const string nameOutputPath = "attachment_name.txt";

        // Verify files exist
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

        // Load the PDF, add an embedded file, retrieve its name, and save the name
        using (Document doc = new Document(inputPdfPath))
        {
            // Add the file as an embedded file with a description
            using (FileStream attachStream = File.OpenRead(attachmentPath))
            {
                // NOTE: FileSpecification constructor expects (Stream, string)
                FileSpecification fileSpec = new FileSpecification(attachStream, Path.GetFileName(attachmentPath))
                {
                    Description = "Sample attachment added via Aspose.Pdf"
                };

                // Add to the EmbeddedFiles collection (1‑based indexing)
                doc.EmbeddedFiles.Add(fileSpec.Name, fileSpec);
            }

            // Retrieve the embedded file specification – collection is 1‑based
            if (doc.EmbeddedFiles != null && doc.EmbeddedFiles.Count > 0)
            {
                // Since we just added one file, it will be at index 1
                FileSpecification retrievedSpec = doc.EmbeddedFiles[1];
                string embeddedFileName = retrievedSpec.Name; // the stored name

                // Save the retrieved name to a text file
                File.WriteAllText(nameOutputPath, embeddedFileName);
                Console.WriteLine($"Embedded file name saved to '{nameOutputPath}': {embeddedFileName}");
            }
            else
            {
                Console.Error.WriteLine("Embedded file not found after addition.");
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
            Console.WriteLine($"Modified PDF saved to '{outputPdfPath}'.");
        }
    }
}
