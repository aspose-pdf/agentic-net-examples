// Decrypt PDF Using Owner Password with Aspose.Pdf
//
// Demonstrates loading an encrypted PDF by providing the owner password, automatically decrypting
// it, and saving the result as an unprotected PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades decryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string encryptedPath = "encrypted.pdf";
        const string decryptedPath = "decrypted.pdf";
        const string ownerPassword = "owner123";

        if (!File.Exists(encryptedPath))
        {
            Console.Error.WriteLine($"File not found: {encryptedPath}");
            return;
        }

        // Load the encrypted PDF using the owner password. The Document constructor
        // that accepts a password automatically decrypts the file.
        using (var doc = new Document(encryptedPath, ownerPassword))
        {
            // Save the decrypted version to a new file.
            doc.Save(decryptedPath);
        }

        Console.WriteLine($"Decrypted PDF saved to '{decryptedPath}'.");
    }
}
