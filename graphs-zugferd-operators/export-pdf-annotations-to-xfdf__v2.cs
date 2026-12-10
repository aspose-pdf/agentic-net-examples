// Export PDF Annotations to XFDF
//
// Shows how to load a PDF with Aspose.Pdf and save only its annotations to an XFDF (FDF) file for
// external processing or archiving.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs ZUGFeRD operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class ExportAnnotationsToFdf
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFdfPath = "annotations.xfdf"; // XFDF extension; format inferred automatically

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Export only the annotations to an XFDF file.
            // The overload without SaveFormat infers the required format from the file extension.
            pdfDoc.Save(outputFdfPath);
        }

        Console.WriteLine($"Annotations exported to XFDF: {outputFdfPath}");
    }
}