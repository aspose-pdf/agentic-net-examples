// Re‑encrypt PDF with New Passwords Using RC4 128‑bit
//
// The example opens a password‑protected PDF, assigns new user and owner passwords, sets basic
// permissions, re‑encrypts the document with the RC4 128‑bit algorithm, and saves the result.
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
        const string outputPath = "changedEncryptRC4.pdf";
        const string oldOwnerPassword = "ownerOld";
        const string newUserPassword = "userNew2";
        const string newOwnerPassword = "ownerNew2";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the PDF using the existing owner password.
            using (Document doc = new Document(inputPath, oldOwnerPassword))
            {
                // Set desired permissions (example: allow printing and content extraction).
                Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

                // Re‑encrypt with new passwords and RC4x128 algorithm.
                doc.Encrypt(newUserPassword, newOwnerPassword, perms, CryptoAlgorithm.RC4x128);

                // Save the updated PDF.
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved as '{outputPath}'.");
        }
        catch (InvalidPasswordException ex)
        {
            Console.Error.WriteLine($"Password error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}