// Check PDF Encryption Status and Write to File
//
// Demonstrates how to bind a PDF to Aspose.Pdf.Facades.PdfFileInfo, determine if it is encrypted,
// and save the boolean result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;   // PdfFileInfo resides here

class Program
{
    static void Main()
    {
        const string pdfPath   = "input.pdf";
        const string resultPath = "isEncrypted.txt";

        // Verify the PDF file exists before processing
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind the PDF file to a PdfFileInfo instance
        PdfFileInfo fileInfo = new PdfFileInfo(pdfPath);

        // Check whether the PDF is encrypted
        bool isEncrypted = fileInfo.IsEncrypted;

        // Write the boolean result to a text file
        try
        {
            File.WriteAllText(resultPath, isEncrypted.ToString());
            Console.WriteLine($"Encryption status written to '{resultPath}': {isEncrypted}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write result: {ex.Message}");
        }
    }
}