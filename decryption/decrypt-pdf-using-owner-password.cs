// Decrypt PDF Using Owner Password with Aspose.Pdf
//
// Shows how to open an encrypted PDF with the owner password, remove its encryption using
// Document.Decrypt, and save the unencrypted file.
//
// Aspose.PDF for .NET 26.12.0 example (Decryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string encryptedPath = "encrypted.pdf";
        const string ownerPassword = "owner123";
        const string outputPath    = "decrypted.pdf";

        if (!File.Exists(encryptedPath))
        {
            Console.Error.WriteLine($"File not found: {encryptedPath}");
            return;
        }

        // Open the encrypted PDF using the owner password.
        // The password argument works for both user and owner passwords.
        using (Document doc = new Document(encryptedPath, ownerPassword))
        {
            // Remove encryption. Decrypt() takes no parameters.
            doc.Decrypt();

            // Save the now‑unencrypted PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Decrypted PDF saved to '{outputPath}'.");
    }
}