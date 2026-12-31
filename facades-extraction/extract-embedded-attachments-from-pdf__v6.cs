// Extract PDF Attachments and Create an Index File
//
// Demonstrates how to use Aspose.Pdf to extract all embedded attachments from a PDF, save them to a
// folder, and generate a text file that lists each attachment name.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";          // source PDF
        const string outputDir  = "Attachments";       // folder for extracted files
        const string indexFile  = "AttachmentsIndex.txt";

        // Verify source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // Extract all embedded attachments using PdfExtractor
            using (PdfExtractor extractor = new PdfExtractor())
            {
                extractor.BindPdf(inputPdf);
                extractor.ExtractAttachment(outputDir);
            }

            // Retrieve attachment names via the Document API (EmbeddedFileCollection is 1‑based)
            Document doc = new Document(inputPdf);
            var embedded = doc.EmbeddedFiles;
            List<string> attachmentNames = new List<string>();
            for (int i = 1; i <= embedded.Count; i++)
            {
                FileSpecification fileSpec = embedded[i];
                if (fileSpec != null && !string.IsNullOrEmpty(fileSpec.Name))
                {
                    attachmentNames.Add(fileSpec.Name);
                }
            }

            // Write the list of attachment names to AttachmentsIndex.txt inside the output folder
            string indexPath = Path.Combine(outputDir, indexFile);
            File.WriteAllLines(indexPath, attachmentNames);

            Console.WriteLine("All attachments extracted and index file created successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
