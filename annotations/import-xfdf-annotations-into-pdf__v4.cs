// Import XFDF Annotations with Callout Lines into PDF
//
// Demonstrates loading a PDF, importing FreeTextAnnotations (including callout lines) from an XFDF
// file using Aspose.Pdf, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath    = "input.pdf";
        const string xfdfPath   = "annotations.xfdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        if (!File.Exists(xfdfPath))
        {
            Console.Error.WriteLine($"XFDF not found: {xfdfPath}");
            return;
        }

        // Load the PDF, import annotations from the XFDF file (including FreeTextAnnotations with callout lines), and save.
        using (Document doc = new Document(pdfPath))
        {
            // Import annotations from XFDF using the core API. No extra Xfdf assembly is required.
            doc.ImportAnnotationsFromXfdf(xfdfPath);

            // Save the updated PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotations imported and saved to '{outputPath}'.");
    }
}
