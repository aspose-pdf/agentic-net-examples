// Convert Multiple PDFs to DOCX with Flow Recognition
//
// Shows how to load several PDF files and save each as a DOCX using Aspose.Pdf's DocSaveOptions
// with Flow recognition mode.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input PDF files (adjust paths as needed)
        string[] pdfFiles = { "first.pdf", "second.pdf", "third.pdf" };

        // Ensure the files exist before processing
        foreach (string pdfPath in pdfFiles)
        {
            if (!File.Exists(pdfPath))
            {
                Console.Error.WriteLine($"Input file not found: {pdfPath}");
                return;
            }
        }

        // Convert each PDF to DOCX
        foreach (string pdfPath in pdfFiles)
        {
            string docxPath = Path.ChangeExtension(pdfPath, ".docx");

            try
            {
                // Load PDF inside a using block for deterministic disposal
                using (Document pdfDoc = new Document(pdfPath))
                {
                    // Configure DOCX save options – use the Mode property for recognition
                    DocSaveOptions saveOptions = new DocSaveOptions();
                    saveOptions.Mode = DocSaveOptions.RecognitionMode.Flow;
                    // Optional: saveOptions.RecognizeBullets = true;

                    // Save as DOCX; the format is inferred from the file extension
                    pdfDoc.Save(docxPath, saveOptions);
                }

                Console.WriteLine($"Converted '{pdfPath}' → '{docxPath}'");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error converting '{pdfPath}': {ex.Message}");
            }
        }
    }
}
