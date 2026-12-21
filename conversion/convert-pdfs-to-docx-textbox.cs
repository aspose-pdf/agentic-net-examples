// Convert Multiple PDFs to DOCX with Textbox Recognition
//
// Demonstrates how to batch‑convert local PDF files to DOCX using Aspose.Pdf's DocSaveOptions with
// the textbox recognition mode.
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
                Console.Error.WriteLine($"Source file not found: {pdfPath}");
                continue;
            }

            // Determine the output DOCX file name
            string docxPath = Path.ChangeExtension(pdfPath, ".docx");

            // Load the PDF inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(pdfPath))
            {
                // Configure DocSaveOptions to produce DOCX using textbox recognition mode
                var docOptions = new DocSaveOptions();
                docOptions.Mode = DocSaveOptions.RecognitionMode.Textbox;

                // Save the document as DOCX with the specified options
                pdfDoc.Save(docxPath, docOptions);
            }

            Console.WriteLine($"Converted '{pdfPath}' to '{docxPath}'.");
        }
    }
}