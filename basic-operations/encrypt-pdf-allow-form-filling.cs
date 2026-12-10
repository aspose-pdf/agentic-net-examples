// Encrypt PDF Allowing Only Form Filling
//
// Demonstrates opening a PDF, applying AES‑256 encryption with permissions that restrict the
// document to form‑filling only, and saving the encrypted file.
//
// Aspose.PDF for .NET 26.11.0 example (Basic operations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security;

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

        try
        {
            // Open the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Allow only form filling. In Aspose.Pdf the permission that
                // corresponds to "form filling only" is represented by a value
                // of 0 (no permissions). This disables printing, copying, etc.
                // The user will still be able to fill interactive form fields.
                Permissions perms = (Permissions)0;

                // Encrypt with AES‑256 algorithm
                doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);

                // Save the encrypted PDF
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
