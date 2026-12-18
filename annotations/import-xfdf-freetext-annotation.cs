// Import XFDF FreeText Callout Annotations into PDF
//
// Loads a PDF document, imports FreeText annotations with callout lines from an XFDF file using
// Aspose.Pdf, and saves the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath   = "input.pdf";      // source PDF
        const string xfdfPath  = "annotations.xfdf"; // XFDF containing FreeTextAnnotation with callout
        const string outputPath = "output.pdf";    // result PDF

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xfdfPath))
        {
            Console.Error.WriteLine($"XFDF file not found: {xfdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(pdfPath))
        {
            // Import annotations from the XFDF file using the correct core API method
            pdfDoc.ImportAnnotationsFromXfdf(xfdfPath);

            // Save the updated PDF (PDF format, no extra SaveOptions needed)
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"Annotations imported and saved to '{outputPath}'.");
    }
}
