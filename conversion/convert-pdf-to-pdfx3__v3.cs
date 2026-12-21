// Convert PDF to PDF/X-3 and Save
//
// Demonstrates loading a PDF with Aspose.Pdf, converting it to PDF/X‑3 format, and saving the
// resulting PDF/X file to an output directory.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input PDF file
        const string inputPdfPath = "input.pdf";

        // Directory where the PDF/X file will be saved
        const string outputDirectory = "OutputPdfX";

        // Ensure the input file exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Create the output directory if it does not exist
        Directory.CreateDirectory(outputDirectory);

        // Build the full output path (PDF/X file)
        string outputPdfXPath = Path.Combine(outputDirectory, "output_pdfx.pdf");

        try
        {
            // Load the source PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                // Convert the document to PDF/X‑3 format.
                // The overload writes a conversion log (optional) and specifies the target format.
                string conversionLog = Path.Combine(outputDirectory, "conversion_log.xml");
                doc.Convert(conversionLog, PdfFormat.PDF_X_3, ConvertErrorAction.Delete);

                // Save the converted PDF/X document to the designated output path.
                doc.Save(outputPdfXPath);
            }

            Console.WriteLine($"PDF/X document saved to: {outputPdfXPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion or saving: {ex.Message}");
        }
    }
}