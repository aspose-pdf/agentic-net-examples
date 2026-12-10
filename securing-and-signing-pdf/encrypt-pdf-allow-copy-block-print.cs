// Encrypt PDF and Allow Copying While Blocking Printing
//
// Demonstrates how to encrypt a PDF using AES‑256, set permissions to allow content extraction
// (copy) and prevent printing, and save the protected document.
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
        const string userPassword   = "user123";
        const string ownerPassword  = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set permissions: allow content extraction (copying) but do NOT include PrintDocument
            Permissions perms = Permissions.ExtractContent;

            // Encrypt using AES-256 (preferred algorithm)
            doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);

            // Save the encrypted PDF
            doc.Save(encryptedPath);
        }

        Console.WriteLine($"Encrypted PDF saved to '{encryptedPath}'.");
    }
}