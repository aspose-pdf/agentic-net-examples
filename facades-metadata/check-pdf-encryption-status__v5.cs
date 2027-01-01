// Check PDF Encryption Status and Save Result
//
// Demonstrates using Aspose.Pdf.Facades.PdfFileInfo to determine if a PDF is encrypted and writing
// the boolean outcome to a text file.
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
        const string outputPath = "EncryptionFlag.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // PdfFileInfo provides metadata about a PDF, including encryption status.
            using (PdfFileInfo pdfInfo = new PdfFileInfo(pdfPath))
            {
                bool isEncrypted = pdfInfo.IsEncrypted;
                // Write the boolean result as text to the output file.
                File.WriteAllText(outputPath, isEncrypted.ToString());
                Console.WriteLine($"Encryption status ({isEncrypted}) written to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}