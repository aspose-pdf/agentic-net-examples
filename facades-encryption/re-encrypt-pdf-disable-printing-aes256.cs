// Re‑encrypt PDF with New Passwords and Disable Printing (AES‑256)
//
// Loads a password‑protected PDF, removes all permissions to disable printing, and re‑applies
// 256‑bit AES encryption with new user and owner passwords.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "encrypted_input.pdf";
        const string outputPath = "reprotected_output.pdf";
        const string oldUserPassword = "oldPassword";
        const string newUserPassword = "newUserPassword";
        const string newOwnerPassword = "newOwnerPassword";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the existing user password
            using (Document doc = new Document(inputPath, oldUserPassword))
            {
                // Disable printing by not granting the PrintDocument permission
                Aspose.Pdf.Permissions permissions = (Aspose.Pdf.Permissions)0; // no permissions

                // Apply 256‑bit AES encryption with the new passwords
                doc.Encrypt(newUserPassword, newOwnerPassword, permissions, Aspose.Pdf.CryptoAlgorithm.AESx256);

                // Save the updated PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Re‑encrypted PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}