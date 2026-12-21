// Convert PDFs to PDF/X-4 with ICC Profile
//
// Demonstrates how to batch‑convert all PDF files in a folder to PDF/X‑4 compliance using a
// specified ICC profile and save the resulting documents.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input folder containing PDF files
        const string inputFolder = @"folderA";
        // Output folder for PDF/X-4 compliant files
        const string outputFolder = @"folderA\PdfX4";
        // Path to the ICC profile to be used for PDF/X-4 conversion
        const string iccProfilePath = @"profileK.icc";

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Iterate over all PDF files in the input folder
        foreach (string pdfPath in Directory.GetFiles(inputFolder, "*.pdf"))
        {
            // Determine output file name (same name with _pdfx4 suffix)
            string fileName = Path.GetFileNameWithoutExtension(pdfPath);
            string outputPath = Path.Combine(outputFolder, $"{fileName}_pdfx4.pdf");

            // Load the source PDF inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Set up conversion options for PDF/X-4 with the specified ICC profile
                var convOptions = new PdfFormatConversionOptions(PdfFormat.PDF_X_4)
                {
                    // Correct property name for the ICC profile file
                    IccProfileFileName = iccProfilePath
                };

                // Perform the conversion to PDF/X-4
                doc.Convert(convOptions);

                // Save the converted document as a regular PDF (the internal representation is now PDF/X-4)
                doc.Save(outputPath, SaveFormat.Pdf);
            }

            Console.WriteLine($"Converted '{pdfPath}' → '{outputPath}'");
        }
    }
}
