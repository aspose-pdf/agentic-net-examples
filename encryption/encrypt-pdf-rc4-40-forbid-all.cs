// Encrypt PDF with RC4 40‑bit and forbid all permissions
//
// Demonstrates how to encrypt a PDF using Aspose.Pdf by setting user and owner passwords, applying
// RC4 40‑bit encryption, forbidding all permissions, and saving the encrypted file.
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, apply encryption, and save
        using (Document doc = new Document(inputPath))
        {
            // Forbid all permissions (equivalent to DocumentPrivilege.ForbidAll)
            Permissions perms = (Permissions)0; // no flags set

            // Encrypt with RC4 40‑bit algorithm
            doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.RC4x40);

            // Save the encrypted document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
    }
}
