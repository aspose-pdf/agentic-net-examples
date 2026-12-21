// Convert PDFs to PDF/X-4 with Aspose.Pdf
//
// Demonstrates how to batch‑convert all PDF files in a folder to PDF/X-4 using the default
// output‑intent profile and save the converted files to an output directory.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Determine a reliable base directory (the folder where the executable runs)
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;

        // Resolve input directory – fall back to baseDir if the expected folder is missing
        string inputDir = Path.Combine(baseDir, "directoryB");
        if (!Directory.Exists(inputDir))
        {
            Console.WriteLine($"Input directory '{inputDir}' not found. Using base directory instead: {baseDir}");
            inputDir = baseDir;
        }

        // Resolve (and create) output directory
        string outputDir = Path.Combine(baseDir, "directoryB_Output");
        Directory.CreateDirectory(outputDir);

        // Get all PDF files in the input directory (non‑recursive)
        string[] pdfFiles = Directory.GetFiles(inputDir, "*.pdf");
        if (pdfFiles.Length == 0)
        {
            Console.WriteLine($"No PDF files found in '{inputDir}'." );
            return;
        }

        foreach (string inputPath in pdfFiles)
        {
            // Build the output file path – same name, placed in the output directory
            string fileName = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(outputDir, fileName + "_PDFX4.pdf");

            try
            {
                // Open the source PDF inside a using block for deterministic disposal
                using (Document doc = new Document(inputPath))
                {
                    // Create conversion options for PDF/X‑4 using the default output‑intent profile
                    PdfFormatConversionOptions conversionOptions = new PdfFormatConversionOptions(PdfFormat.PDF_X_4);

                    // Perform the conversion. This modifies the document in‑place.
                    doc.Convert(conversionOptions);

                    // Save the converted document. The Save method writes a regular PDF file.
                    doc.Save(outputPath);
                }

                Console.WriteLine($"Converted '{inputPath}' → '{outputPath}'");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing '{inputPath}': {ex.Message}");
            }
        }

        Console.WriteLine("All files have been processed.");
    }
}
