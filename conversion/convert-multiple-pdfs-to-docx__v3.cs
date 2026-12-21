// Convert Multiple PDFs to DOCX with Flow Recognition and Bullets
//
// Demonstrates how to batch‑convert local PDF files to DOCX using Aspose.Pdf's DocSaveOptions with
// flow recognition mode and bullet detection enabled.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // List of PDF files to convert.
        string[] inputFiles = { "input1.pdf", "input2.pdf", "input3.pdf" };
        // Output directory for the generated DOCX files.
        string outputDir = "DocxOutputs";

        Directory.CreateDirectory(outputDir);

        foreach (string inputPath in inputFiles)
        {
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                continue;
            }

            // Build the output DOCX file path.
            string outputPath = Path.Combine(outputDir,
                Path.GetFileNameWithoutExtension(inputPath) + ".docx");

            // Load the PDF inside a using block for deterministic disposal.
            using (Document pdfDoc = new Document(inputPath))
            {
                // Configure DocSaveOptions for DOCX output with flow recognition and bullet detection.
                var saveOptions = new DocSaveOptions();
                // Set the recognition mode (Flow) and enable bullet detection.
                saveOptions.Mode = DocSaveOptions.RecognitionMode.Flow;
                saveOptions.RecognizeBullets = true;

                // Save the PDF as DOCX using the specified options.
                pdfDoc.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"Converted '{inputPath}' to '{outputPath}'.");
        }
    }
}