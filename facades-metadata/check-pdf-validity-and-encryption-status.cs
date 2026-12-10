// Check PDF Validity and Encryption Status
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileInfo to verify that a file is a PDF and whether
// it is encrypted, then writes the results to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;   // PdfFileInfo resides here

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

        try
        {
            // PdfFileInfo implements IDisposable, so wrap it in a using block
            using (PdfFileInfo info = new PdfFileInfo())
            {
                // Bind the PDF file to the PdfFileInfo instance
                info.BindPdf(inputPdfPath);

                // Retrieve the required flags
                bool isPdf = info.IsPdfFile;
                bool isEncrypted = info.IsEncrypted;

                // Prepare the output text
                string result = $"IsPdfFile={isPdf}{Environment.NewLine}IsEncrypted={isEncrypted}";

                // Write the flags to the text file
                File.WriteAllText(outputTxtPath, result);

                Console.WriteLine($"File status written to '{outputTxtPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}