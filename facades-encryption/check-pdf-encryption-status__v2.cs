// Check PDF Encryption Status
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades, bind it to PdfFileInfo, determine whether
// the document is encrypted, and write the result to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "encryption_status.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Bind the PDF to PdfFileInfo to inspect its properties
        PdfFileInfo fileInfo = new PdfFileInfo();
        fileInfo.BindPdf(pdfPath);

        // Determine encryption status
        string status = fileInfo.IsEncrypted ? "Encrypted" : "Not encrypted";

        // Write the result to a text file
        try
        {
            File.WriteAllText(outputPath, status);
            Console.WriteLine($"Encryption status written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}