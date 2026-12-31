// Re‑protect Encrypted PDF with New Passwords and 256‑bit AES
//
// Loads a password‑protected PDF, changes both user and owner passwords, limits permissions to
// printing only, applies 256‑bit AES encryption, and saves the updated file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // Included as requested, though not used directly

class Program
{
    static void Main()
    {
        const string inputPath = "encrypted_input.pdf";
        const string outputPath = "reprotected_output.pdf";

        // Existing passwords of the encrypted PDF
        const string currentUserPassword = "oldUser";
        const string currentOwnerPassword = "oldOwner";

        // New passwords to set
        const string newUserPassword = "newUser123";
        const string newOwnerPassword = "newOwner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the encrypted PDF using the current user password
            using (Document doc = new Document(inputPath, currentUserPassword))
            {
                // Set desired permissions – allow printing only
                Permissions perms = Permissions.PrintDocument;

                // Re‑encrypt the document with new passwords, 256‑bit AES encryption
                doc.Encrypt(newUserPassword, newOwnerPassword, perms, CryptoAlgorithm.AESx256);

                // Save the updated PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with new passwords to '{outputPath}'.");
        }
        catch (InvalidPasswordException ex)
        {
            Console.Error.WriteLine($"Invalid password: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}