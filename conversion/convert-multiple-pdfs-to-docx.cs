// Convert Multiple PDFs to DOCX
//
// Shows how to load several PDF files and save each one as a DOCX document using Aspose.Pdf's
// DocSaveOptions.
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
                    // Set up DocSaveOptions to produce DOCX format
                    DocSaveOptions saveOptions = new DocSaveOptions
                    {
                        Format = DocSaveOptions.DocFormat.DocX
                    };

                    // Save the document as DOCX using the specified options
                    pdfDoc.Save(docxPath, saveOptions);
                }

                Console.WriteLine($"Converted '{pdfPath}' to '{docxPath}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error converting '{pdfPath}': {ex.Message}");
            }
        }
    }
}