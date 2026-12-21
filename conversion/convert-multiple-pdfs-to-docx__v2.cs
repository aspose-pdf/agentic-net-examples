// Convert Multiple PDFs to DOCX with Textbox Recognition
//
// Demonstrates how to load several PDF files and save each as a DOCX document using Aspose.Pdf with
// textbox recognition mode and bullet detection enabled.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // List of PDF files to convert
        string[] pdfFiles = { "file1.pdf", "file2.pdf", "file3.pdf" };

        foreach (string pdfPath in pdfFiles)
        {
            if (!File.Exists(pdfPath))
            {
                Console.Error.WriteLine($"Input file not found: {pdfPath}");
                continue;
            }

            // Output DOCX file name (same base name, .docx extension)
            string docxPath = Path.ChangeExtension(pdfPath, ".docx");

            try
            {
                // Load PDF inside a using block for deterministic disposal
                using (Document pdfDoc = new Document(pdfPath))
                {
                    // Configure DOCX save options as required
                    var saveOpts = new DocSaveOptions();
                    // Set the desired output format (DOCX)
                    saveOpts.Format = DocSaveOptions.DocFormat.DocX;
                    // Set the recognition mode – use the Mode property, not a non‑existent RecognitionMode property
                    saveOpts.Mode = DocSaveOptions.RecognitionMode.Textbox;
                    // Enable bullet recognition
                    saveOpts.RecognizeBullets = true;

                    // Save as DOCX using the specified options
                    pdfDoc.Save(docxPath, saveOpts);
                }

                Console.WriteLine($"Converted '{pdfPath}' → '{docxPath}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error converting '{pdfPath}': {ex.Message}");
            }
        }
    }
}
