// Convert Multiple PDFs to DOCX with Bullets Recognition
//
// Demonstrates how to load several PDF files and save each as a DOCX document using Aspose.Pdf with
// bullet recognition enabled.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input PDF files
        string[] pdfFiles = { "file1.pdf", "file2.pdf", "file3.pdf" };
        // Directory for DOCX outputs
        string outputDir = "DocxOutputs";

        Directory.CreateDirectory(outputDir);

        // Configure DOCX save options
        DocSaveOptions saveOptions = new DocSaveOptions
        {
            Format = DocSaveOptions.DocFormat.DocX,
            RecognizeBullets = true
        };

        foreach (string pdfPath in pdfFiles)
        {
            if (!File.Exists(pdfPath))
            {
                Console.Error.WriteLine($"Input file not found: {pdfPath}");
                continue;
            }

            string outputPath = Path.Combine(outputDir,
                Path.GetFileNameWithoutExtension(pdfPath) + ".docx");

            try
            {
                // Load PDF and save as DOCX using explicit options
                using (Document doc = new Document(pdfPath))
                {
                    doc.Save(outputPath, saveOptions);
                }

                Console.WriteLine($"Converted '{pdfPath}' → '{outputPath}'");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error converting '{pdfPath}': {ex.Message}");
            }
        }
    }
}