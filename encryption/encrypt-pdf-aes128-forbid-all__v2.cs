// Encrypt PDF with AES‑128 and No Permissions
//
// Demonstrates how to load a PDF, apply AES‑128 encryption with a user and owner password, forbid
// all permissions, and save the encrypted file.
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";          // source PDF
        const string outputPath = "userZownerZ.pdf";    // encrypted PDF
        const string userPassword  = "userZ";
        const string ownerPassword = "ownerZ";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF and keep the Document alive until Save completes
            using (Document doc = new Document(inputPath))
            {
                // Apply encryption: AES‑128, forbid all permissions (no flags set)
                Permissions perms = (Permissions)0; // equivalent to "no permissions"
                doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx128);

                // Save the encrypted document
                doc.Save(outputPath);
            }

            Console.WriteLine($"Encrypted PDF saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
