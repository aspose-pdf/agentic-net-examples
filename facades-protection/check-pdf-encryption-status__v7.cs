// Check PDF Encryption Status with PdfFileInfo
//
// Demonstrates how to load a PDF using Aspose.Pdf.Facades, read its IsEncrypted property, and write
// the result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "isEncrypted.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Load PDF file information using the Facades API
            PdfFileInfo pdfInfo = new PdfFileInfo(pdfPath);
            bool isEncrypted = pdfInfo.IsEncrypted;

            // Write the result to a text file
            File.WriteAllText(outputPath, isEncrypted.ToString());
            Console.WriteLine($"IsEncrypted = {isEncrypted} written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}