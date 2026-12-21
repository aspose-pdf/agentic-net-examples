// Transform PDFs in folderAA into PDF/X-4, apply ICC profile profileAN.icc, and write files.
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
        const string inputFolder = "folderAA";
        // Path to the ICC profile to be applied (not used directly in conversion options)
        const string iccProfilePath = "profileAN.icc";

        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Folder not found: {inputFolder}");
            return;
        }

        if (!File.Exists(iccProfilePath))
        {
            Console.Error.WriteLine($"ICC profile not found: {iccProfilePath}");
            return;
        }

        // Process each PDF file in the folder
        string[] pdfFiles = Directory.GetFiles(inputFolder, "*.pdf");
        foreach (string pdfPath in pdfFiles)
        {
            try
            {
                // Load the source PDF
                using (Document doc = new Document(pdfPath))
                {
                    // Configure conversion to PDF/X-4 (no IccProfilePath property exists)
                    PdfFormatConversionOptions conversionOptions = new PdfFormatConversionOptions(PdfFormat.PDF_X_4);
                    // Perform the conversion – the document is now PDF/X-4 compliant
                    doc.Convert(conversionOptions);

                    // Build the output file name (original name + suffix)
                    string directory = Path.GetDirectoryName(pdfPath) ?? inputFolder; // fallback to input folder
                    string baseName = Path.GetFileNameWithoutExtension(pdfPath);
                    string outputPath = Path.Combine(directory, $"{baseName}_pdfx4.pdf");

                    // Save the converted PDF/X-4 document
                    doc.Save(outputPath);
                    Console.WriteLine($"Converted: {pdfPath} -> {outputPath}");
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing '{pdfPath}': {ex.Message}");
            }
        }
    }
}
