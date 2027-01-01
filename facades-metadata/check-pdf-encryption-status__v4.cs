// Check PDF Encryption Status
//
// Loads a PDF using Aspose.Pdf.Facades.PdfFileInfo, determines whether it is encrypted, and writes
// the result to a text file.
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
        const string outputPath = "EncryptionStatus.txt";

        // Verify the source PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load PDF file information using Aspose.Pdf.Facades
        // PdfFileInfo implements IDisposable, so wrap it in a using block
        using (PdfFileInfo fileInfo = new PdfFileInfo(pdfPath))
        {
            // Check whether the PDF is encrypted
            bool isEncrypted = fileInfo.IsEncrypted;

            // Prepare the status text
            string status = isEncrypted ? "Encrypted" : "Not Encrypted";

            // Write the outcome to a text file
            File.WriteAllText(outputPath, status);
            Console.WriteLine($"Encryption status written to '{outputPath}'.");
        }
    }
}