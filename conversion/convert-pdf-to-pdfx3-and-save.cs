// Convert PDF to PDF/X-3 and Save via MemoryStream
//
// Shows how to load a PDF with Aspose.Pdf, convert it to PDF/X-3 using PdfFormatConversionOptions,
// and persist the converted document from a MemoryStream to a file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output_pdfx3.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the source PDF
        using (Document doc = new Document(inputPdfPath))
        {
            // Set up conversion options for PDF/X-3
            PdfFormatConversionOptions conversionOpts = new PdfFormatConversionOptions(PdfFormat.PDF_X_3)
            {
                OptimizeFileSize = true
                // PuaSymbolsProcessingStrategy can be set here if needed
            };

            // Perform the conversion
            doc.Convert(conversionOpts);

            // Save the converted PDF/X-3 document to a memory stream
            using (MemoryStream pdfStream = new MemoryStream())
            {
                doc.Save(pdfStream); // Save as PDF (default format)

                // Persist the stream to a file
                File.WriteAllBytes(outputPdfPath, pdfStream.ToArray());
            }
        }

        Console.WriteLine($"PDF/X-3 file saved to '{outputPdfPath}'.");
    }
}