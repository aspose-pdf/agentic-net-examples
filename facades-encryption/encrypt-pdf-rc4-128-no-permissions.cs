// Encrypt PDF with 128‑bit RC4 and No Permissions
//
// Shows how to load a PDF, apply 128‑bit RC4 encryption with user and owner passwords, forbid all
// permissions, and save the encrypted document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "encrypted.pdf";
        const string userPassword  = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document.
            Document pdfDocument = new Document(inputPath);

            // Encrypt the document:
            // • No permissions (equivalent to DocumentPrivilege.ForbidAll).
            // • 128‑bit RC4 encryption.
            // • User and owner passwords as supplied.
            pdfDocument.Encrypt(
                userPassword,
                ownerPassword,
                (Permissions)0,               // ForbidAll – no permissions granted.
                CryptoAlgorithm.RC4x128);    // 128‑bit RC4 algorithm.

            // Save the encrypted PDF.
            pdfDocument.Save(outputPath);

            Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
