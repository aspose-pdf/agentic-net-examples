// Convert Multiple PDFs to DOCX with Enhanced Flow Mode
//
// Demonstrates loading local PDF files and saving each as a DOCX document using Aspose.Pdf's
// DocSaveOptions with the EnhancedFlow recognition mode.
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
            // Verify the source PDF exists
            if (!File.Exists(pdfPath))
            {
                Console.Error.WriteLine($"File not found: {pdfPath}");
                continue;
            }

            // Determine output DOCX path (same name, .docx extension)
            string docxPath = Path.ChangeExtension(pdfPath, ".docx");

            // Load the PDF inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(pdfPath))
            {
                // Configure DocSaveOptions for DOCX output with EnhancedFlow mode
                var saveOptions = new DocSaveOptions();
                saveOptions.Format = DocSaveOptions.DocFormat.DocX;               // output format
                saveOptions.Mode = DocSaveOptions.RecognitionMode.EnhancedFlow; // recognition mode

                // Save the PDF as DOCX using the specified options
                pdfDoc.Save(docxPath, saveOptions);
            }

            Console.WriteLine($"Converted '{pdfPath}' to '{docxPath}'.");
        }
    }
}
