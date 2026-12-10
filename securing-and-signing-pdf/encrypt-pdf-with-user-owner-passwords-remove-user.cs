// Encrypt PDF with User and Owner Passwords then Remove User Password
//
// The example demonstrates encrypting a PDF with both user and owner passwords using Aspose.Pdf,
// then re‑encrypting it with an empty user password to remove the user password while preserving
// encryption.
//
// Aspose.PDF for .NET 26.11.0 example (Securing and signing PDF), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath      = "input.pdf";
        const string encryptedPath  = "encrypted.pdf";
        const string finalPath      = "final.pdf";

        const string userPassword   = "user123";
        const string ownerPassword  = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Step 1: Encrypt with both user and owner passwords
        using (Document doc = new Document(inputPath))
        {
            Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;
            doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);
            doc.Save(encryptedPath);
        }

        // Step 2: Open the encrypted PDF using the user password
        // and re‑encrypt with an empty user password (effectively removing it)
        using (Document encDoc = new Document(encryptedPath, userPassword))
        {
            Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;
            // Empty string for user password removes the requirement to supply it
            encDoc.Encrypt(string.Empty, ownerPassword, perms, CryptoAlgorithm.AESx256);
            encDoc.Save(finalPath);
        }

        Console.WriteLine($"Encryption updated. Output saved to '{finalPath}'.");
    }
}