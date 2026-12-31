// Encrypt PDF with AES‑256 and Forbid All Permissions
//
// Shows how to encrypt a PDF using AES‑256, set user and owner passwords, and disable all
// permissions with Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "encrypted.pdf";
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF.
        Document pdfDocument = new Document(inputPath);

        // Encrypt the PDF using AES‑256, forbid all permissions, and set user/owner passwords.
        // Use the core API: Permissions enum (flags) and CryptoAlgorithm enum.
        // "ForbidAll" translates to no permission flags (value 0).
        Permissions permissions = 0; // no permissions allowed
        pdfDocument.Encrypt(
            userPassword,
            ownerPassword,
            permissions,
            CryptoAlgorithm.AESx256);

        // Save the encrypted PDF.
        pdfDocument.Save(outputPath);

        Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
    }
}
