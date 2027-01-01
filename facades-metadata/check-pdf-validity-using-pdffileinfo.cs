// Check PDF Validity Using PdfFileInfo
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, verify its IsPdfFile
// property, and write the validation result to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string resultPath = "ValidityCheck.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        bool isPdf = false;

        // PdfFileInfo implements IDisposable; wrap it in a using block.
        using (PdfFileInfo info = new PdfFileInfo(pdfPath))
        {
            // IsPdfFile indicates whether the file is a valid PDF document.
            isPdf = info.IsPdfFile;
        }

        // Record the result in a text file.
        try
        {
            File.WriteAllText(resultPath, $"IsPdfFile: {isPdf}");
            Console.WriteLine($"Result written to {resultPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write result: {ex.Message}");
        }
    }
}