// Export PDF Annotations to XFDF
//
// Shows how to load a PDF using Aspose.Pdf and export all its annotations to an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";   // source PDF
        const string xfdfPath = "annotations.xfdf"; // output XFDF file

        // Verify input file exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"Error: PDF file not found – {pdfPath}");
            return;
        }

        // Load the PDF document using the high‑level Aspose.Pdf API
        using var document = new Document(pdfPath);

        // Export all annotations to the specified XFDF file
        using var xfdfStream = new FileStream(xfdfPath, FileMode.Create, FileAccess.Write);
        document.ExportAnnotationsToXfdf(xfdfStream);

        Console.WriteLine($"Annotations exported to '{xfdfPath}'.");
    }
}
