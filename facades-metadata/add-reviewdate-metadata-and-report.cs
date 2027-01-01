// Set Custom PDF Metadata and Generate Report
//
// Demonstrates loading a PDF with PdfFileInfo, adding or updating a custom metadata entry, saving
// the modified PDF, and creating a text report containing the metadata value.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string outputPdf  = "output.pdf";
        const string reportPath = "ReviewDateReport.txt";
        const string metaKey    = "ReviewDate";
        const string metaValue  = "2023-12-01";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF, set custom metadata, and save the updated file
        PdfFileInfo pdfInfo = new PdfFileInfo();
        pdfInfo.BindPdf(inputPdf);                     // Load the PDF
        pdfInfo.SetMetaInfo(metaKey, metaValue);       // Add/overwrite custom metadata
        pdfInfo.Save(outputPdf);                       // Persist changes (can overwrite original if desired)

        // Generate a simple text report containing the ReviewDate value
        File.WriteAllText(reportPath, metaValue);
        Console.WriteLine($"Metadata '{metaKey}' set to '{metaValue}'. Report written to '{reportPath}'.");
    }
}