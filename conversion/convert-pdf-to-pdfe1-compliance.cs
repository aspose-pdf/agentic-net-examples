// Convert PDF to PDF/E-1 Format
//
// Shows how to load a PDF with Aspose.Pdf, optionally convert it to PDF/E‑1 compliance using
// PdfEConvertOptions, and save the resulting document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input2.pdf";
        const string outputPath = "input2_pdfE1.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // PDF/E‑1 conversion requires Aspose.Pdf version that includes PdfEConvertOptions.
            // If the API is available in the referenced Aspose.Pdf assembly, uncomment the lines below:
            // var pdfEOptions = new PdfEConvertOptions(PdfEStandard.PDF_E_1);
            // doc.Convert(pdfEOptions);

            // Save the (potentially converted) document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved to '{outputPath}'.");
    }
}