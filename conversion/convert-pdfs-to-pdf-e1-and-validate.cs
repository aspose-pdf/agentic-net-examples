// Convert PDFs to PDF/E-1 and Validate Conformance
//
// The example loads PDF files from a folder, converts each to PDF/E-1 format using Aspose.Pdf,
// validates the conformance, and generates human‑readable reports.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class PdfEConverter
{
    static void Main()
    {
        // Base directory of the application (where the executable resides)
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;

        // Input folder containing source PDFs – try the configured folder first,
        // fall back to the current working directory if it does not exist.
        string inputFolder = Path.Combine(baseDir, "folderH");
        if (!Directory.Exists(inputFolder))
        {
            Console.WriteLine($"Input folder '{inputFolder}' not found. Using current directory as fallback.");
            inputFolder = Directory.GetCurrentDirectory();
        }

        // Output folders for converted PDFs and validation reports – always ensure they exist.
        string outputPdfFolder = Path.Combine(baseDir, "output");
        string reportFolder = Path.Combine(baseDir, "reports");
        Directory.CreateDirectory(outputPdfFolder);
        Directory.CreateDirectory(reportFolder);

        // Get all PDF files in the input folder.
        string[] pdfFiles = Directory.GetFiles(inputFolder, "*.pdf");
        if (pdfFiles.Length == 0)
        {
            Console.WriteLine($"No PDF files found in '{inputFolder}'. Nothing to process.");
            return;
        }

        foreach (string inputPath in pdfFiles)
        {
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
            string outputPdfPath = Path.Combine(outputPdfFolder, fileNameWithoutExt + "_pdfE1.pdf");
            string reportPath = Path.Combine(reportFolder, fileNameWithoutExt + "_report.txt");
            // Temporary XML validation report required by Aspose.Pdf API
            string validationXmlPath = Path.Combine(reportFolder, fileNameWithoutExt + "_validation.xml");

            try
            {
                // Verify that the source file actually exists before loading.
                if (!File.Exists(inputPath))
                    throw new FileNotFoundException($"Source PDF not found: {inputPath}");

                // Load the source PDF.
                using (Document doc = new Document(inputPath))
                {
                    // Convert to PDF/E-1 using PdfFormatConversionOptions.
                    var convertOptions = new PdfFormatConversionOptions(PdfFormat.PDF_E_1);
                    doc.Convert(convertOptions);

                    // Save the converted PDF/E-1 file.
                    doc.Save(outputPdfPath);

                    // Validate the converted document against PDF/E-1 conformance.
                    // The Validate method returns a bool and writes an XML report to the supplied path.
                    bool isValid = doc.Validate(validationXmlPath, PdfFormat.PDF_E_1);

                    // Write a human‑readable validation report.
                    using (var writer = new StreamWriter(reportPath, false))
                    {
                        writer.WriteLine($"File: {Path.GetFileName(inputPath)}");
                        writer.WriteLine($"Converted to: {Path.GetFileName(outputPdfPath)}");
                        writer.WriteLine("Conformance: PDF/E-1");
                        writer.WriteLine($"Is Valid: {isValid}");
                        writer.WriteLine();

                        if (File.Exists(validationXmlPath))
                        {
                            writer.WriteLine("Validation XML Report:");
                            writer.WriteLine(File.ReadAllText(validationXmlPath));
                        }
                        else
                        {
                            writer.WriteLine("No validation XML report was generated.");
                        }
                    }
                }

                Console.WriteLine($"Processed: {Path.GetFileName(inputPath)}");
            }
            catch (Exception ex)
            {
                // Write error information to the report file.
                using (var writer = new StreamWriter(reportPath, false))
                {
                    writer.WriteLine($"File: {Path.GetFileName(inputPath)}");
                    writer.WriteLine("Error during processing:");
                    writer.WriteLine(ex.Message);
                }

                Console.Error.WriteLine($"Error processing {Path.GetFileName(inputPath)}: {ex.Message}");
            }
        }

        Console.WriteLine("All files processed.");
    }
}
