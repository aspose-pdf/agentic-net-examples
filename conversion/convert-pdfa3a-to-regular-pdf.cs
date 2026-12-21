// Remove PDF/A-3a Compliance and Save as Regular PDF
//
// Loads a PDF/A-3a file, removes its PDF/A compliance by converting to PDF 1.4, and saves the
// result as a standard PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input_pdfa3a.pdf";
        const string outputPath = "output_regular.pdf";
        const string logPath = "conversion_log.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF/A‑3a document.
            using (Document doc = new Document(inputPath))
            {
                // Convert the PDF/A document to a regular PDF by changing the PDF version.
                // This removes PDF/A compliance metadata.
                doc.Convert(logPath, PdfFormat.v_1_4, ConvertErrorAction.Delete);

                // Save the result as a standard PDF file.
                doc.Save(outputPath);
            }

            Console.WriteLine($"Conversion completed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
