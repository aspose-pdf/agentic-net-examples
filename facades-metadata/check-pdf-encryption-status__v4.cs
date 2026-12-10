// Check PDF Encryption Status with PdfFileInfo
//
// Demonstrates how to load a PDF using Aspose.Pdf.Facades.PdfFileInfo, determine whether it is
// encrypted, and write the result to a text file.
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
        const string outputTxtPath = "EncryptionStatus.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable, so wrap it in a using block
            using (PdfFileInfo info = new PdfFileInfo(inputPdfPath))
            {
                // IsEncrypted indicates whether the PDF is protected with a password
                bool encrypted = info.IsEncrypted;

                string result = encrypted
                    ? "The PDF is encrypted."
                    : "The PDF is not encrypted.";

                // Write the outcome to a text file
                File.WriteAllText(outputTxtPath, result);

                Console.WriteLine($"Encryption status written to '{outputTxtPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}