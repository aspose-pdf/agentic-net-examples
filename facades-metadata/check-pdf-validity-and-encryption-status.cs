// Check PDF Validity and Encryption Status
//
// Demonstrates how to load a PDF with PdfFileInfo, verify that it is a valid PDF, and determine
// whether it is encrypted, then write the results to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "FileStatus.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block
        using (PdfFileInfo fileInfo = new PdfFileInfo())
        {
            // Bind the PDF file to the PdfFileInfo instance
            fileInfo.BindPdf(inputPdfPath);

            // Check if the file is a valid PDF and whether it is encrypted
            bool isPdf = fileInfo.IsPdfFile;
            bool isEncrypted = fileInfo.IsEncrypted;

            // Prepare the status text
            string status = $"IsPdfFile={isPdf}{Environment.NewLine}IsEncrypted={isEncrypted}";

            // Write the flags to FileStatus.txt
            File.WriteAllText(outputTxtPath, status);

            Console.WriteLine($"File status written to '{outputTxtPath}'.");
        }
    }
}