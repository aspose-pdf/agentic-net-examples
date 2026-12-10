// Encrypt PDF with Printing and Copying Permissions
//
// Shows how to load a PDF, apply AES‑256 encryption with user and owner passwords, and set
// permissions to allow printing and content extraction using Aspose.Pdf.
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
        const string encryptedPath = "encrypted.pdf";
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF, set permissions for printing and copying, then encrypt.
            using (Document doc = new Document(inputPath))
            {
                // Permissions: allow printing and allow content extraction (copying).
                Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;
                doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);
                doc.Save(encryptedPath);
            }

            Console.WriteLine($"Encrypted PDF saved to '{encryptedPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}