// Encrypt PDF with RC4 and Check Open Password
//
// Loads a PDF, determines whether it has an open password using PdfFileInfo, then encrypts the
// document with RC4 128‑bit using specified user and owner passwords, and saves the encrypted file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // Added for PdfFileInfo

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "openPwdRC4.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Retrieve file information, including whether it has an open password
        PdfFileInfo fileInfo = new PdfFileInfo(inputPath);
        bool hasOpenPassword = fileInfo.HasOpenPassword;
        Console.WriteLine($"Has open password: {hasOpenPassword}");
        fileInfo.Close(); // Dispose the facade

        // Load the PDF document (PdfFileEditor does not support encryption)
        Document pdfDoc = new Document(inputPath);

        // Define permissions (example: allow printing and content extraction)
        Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

        // Encrypt using RC4x128 algorithm with user password "u6" and owner password "o6"
        pdfDoc.Encrypt("u6", "o6", perms, CryptoAlgorithm.RC4x128);

        // Save the encrypted PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Encrypted PDF saved as '{outputPath}'.");
    }
}
