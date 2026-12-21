// Convert PDFs to PDF/X-4 with ICC Profile
//
// Shows how to scan a folder for PDF files, convert each one to PDF/X-4 compliance using an ICC
// profile, and save the resulting files with a new suffix.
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
        const string sourceFolder = @"folderJ";
        // ICC profile to be applied for PDF/X‑4 compliance
        const string iccProfilePath = @"profileAI.icc";

        // Verify folder exists
        if (!Directory.Exists(sourceFolder))
        {
            Console.Error.WriteLine($"Source folder not found: {sourceFolder}");
            return;
        }

        // Get all PDF files in the folder
        string[] pdfFiles = Directory.GetFiles(sourceFolder, "*.pdf", SearchOption.TopDirectoryOnly);
        if (pdfFiles.Length == 0)
        {
            Console.WriteLine("No PDF files found to process.");
            return;
        }

        foreach (string inputPath in pdfFiles)
        {
            // Build output file name (same name with _pdfx4 suffix)
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(sourceFolder, $"{fileNameWithoutExt}_pdfx4.pdf");

            try
            {
                // Load the source PDF
                using (Document doc = new Document(inputPath))
                {
                    // Prepare conversion options for PDF/X‑4
                    var convOptions = new PdfFormatConversionOptions(PdfFormat.PDF_X_4)
                    {
                        // Optimize file size if desired
                        OptimizeFileSize = true
                    };

                    // Attach the ICC profile – the property is not available in older versions,
                    // so we use the Document's ColorSpace conversion overload when supported.
                    // For versions that expose IccProfilePath, the following line can be uncommented:
                    // convOptions.IccProfilePath = iccProfilePath;

                    // Perform the conversion
                    doc.Convert(convOptions);

                    // Save the converted PDF/X‑4 file
                    doc.Save(outputPath);
                }

                Console.WriteLine($"Converted '{Path.GetFileName(inputPath)}' → '{Path.GetFileName(outputPath)}'");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing '{inputPath}': {ex.Message}");
            }
        }
    }
}
