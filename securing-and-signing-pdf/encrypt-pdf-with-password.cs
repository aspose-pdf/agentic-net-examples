// Encrypt PDF with User and Owner Passwords
//
// Loads a PDF, applies AES‑256 encryption requiring a user password to open and an owner password
// to modify permissions, then saves the protected file.
//
// Aspose.PDF for .NET 26.11.0 example (Securing and signing PDF), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "encrypted.pdf";
        const string userPassword = "open123";
        const string ownerPassword = "edit123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF and apply encryption.
            using (Document doc = new Document(inputPath))
            {
                // Allow printing and content extraction, but disallow modification.
                Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

                // Encrypt: user password required to open, owner password required to change permissions.
                doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);

                // Save the encrypted document.
                doc.Save(outputPath);
            }

            Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}