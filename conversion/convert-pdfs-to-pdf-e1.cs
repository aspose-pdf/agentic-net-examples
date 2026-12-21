// Convert PDFs to PDF/E-1 Compliance
//
// Shows how to batch‑process PDF files in a folder, convert each to PDF/E‑1 compliance with
// Aspose.Pdf, and write the converted files to an output directory.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input folder containing the source PDFs
        const string inputFolder = "inputFolderD";
        // Output folder where PDF/E-1 compliant PDFs will be written
        const string outputFolder = "outputFolderD";

        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder not found: {inputFolder}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Process each PDF file in the input folder
        foreach (string inputPath in Directory.GetFiles(inputFolder, "*.pdf"))
        {
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(outputFolder, $"{fileNameWithoutExt}_PDFE1.pdf");

            try
            {
                // Load the source PDF inside a using block for deterministic disposal
                using (Document doc = new Document(inputPath))
                {
                    // Convert the document to PDF/E-1 compliance
                    PdfFormatConversionOptions conversionOptions = new PdfFormatConversionOptions(PdfFormat.PDF_E_1)
                    {
                        OptimizeFileSize = true // optional optimization
                    };
                    doc.Convert(conversionOptions);

                    // Save the converted document
                    doc.Save(outputPath);
                }

                Console.WriteLine($"Converted '{inputPath}' to PDF/E-1 → '{outputPath}'");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing '{inputPath}': {ex.Message}");
            }
        }
    }
}