// Extract PDF Attachment Names to CSV
//
// Demonstrates loading a PDF with Aspose.Pdf, retrieving the names of embedded file attachments,
// and writing them as a comma‑separated list to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths for input PDF and output text file
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "attachments.txt";

        // Verify the input file exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // The EmbeddedFiles collection holds all file attachments
            var embeddedFiles = pdfDoc.EmbeddedFiles;

            // If there are no attachments, write an empty file
            if (embeddedFiles == null || embeddedFiles.Count == 0)
            {
                File.WriteAllText(outputTxtPath, string.Empty);
                Console.WriteLine("No attachments found.");
                return;
            }

            // Collect attachment names
            string[] names = new string[embeddedFiles.Count];
            for (int i = 0; i < embeddedFiles.Count; i++)
            {
                // Each EmbeddedFile has a Name property
                names[i] = embeddedFiles[i].Name;
            }

            // Join names with commas
            string csv = string.Join(",", names);

            // Write the comma‑separated list to the output file
            File.WriteAllText(outputTxtPath, csv);
            Console.WriteLine($"Attachment names written to '{outputTxtPath}'.");
        }
    }
}