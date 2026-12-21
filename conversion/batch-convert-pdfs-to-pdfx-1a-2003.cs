// Batch Convert PDFs to PDF/X-1a:2003
//
// Shows how to load all PDF files from a folder, convert each to PDF/X-1a:2003 format without an
// external ICC profile, and save the converted files to a separate output directory.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Folder containing source PDFs
        const string inputFolder = "folderF";
        // Folder where converted PDFs will be saved
        const string outputFolder = "folderF_Converted";

        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder not found: {inputFolder}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // Get all PDF files in the source folder
        string[] pdfFiles = Directory.GetFiles(inputFolder, "*.pdf");

        foreach (string pdfPath in pdfFiles)
        {
            string fileName = Path.GetFileNameWithoutExtension(pdfPath);
            string outPath = Path.Combine(outputFolder, $"{fileName}_PDFX1a.pdf");

            try
            {
                // Load each PDF inside a using block for deterministic disposal
                using (Document doc = new Document(pdfPath))
                {
                    // Convert to PDF/X-1a:2003. The Convert method writes a conversion log and
                    // performs the conversion without requiring non‑existent properties such as
                    // EmbedICCProfile.
                    string conversionLog = Path.Combine(outputFolder, $"{fileName}_conversion_log.xml");
                    doc.Convert(conversionLog, PdfFormat.PDF_X_1A, ConvertErrorAction.Delete);

                    // Save the converted PDF
                    doc.Save(outPath);
                }

                Console.WriteLine($"Converted: {pdfPath} -> {outPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing '{pdfPath}': {ex.Message}");
            }
        }
    }
}
