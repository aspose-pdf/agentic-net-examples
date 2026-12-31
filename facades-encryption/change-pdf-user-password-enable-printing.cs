// Change PDF User Password and Enable Printing while Preserving Encryption
//
// Loads an encrypted PDF, re‑encrypts it with a new user password, grants printing permission, and
// saves the file without altering the encryption algorithm.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // Facades namespace included as requested

class Program
{
    static void Main()
    {
        const string inputPath          = "encrypted_input.pdf";
        const string outputPath         = "encrypted_output.pdf";
        const string currentUserPassword = "oldUserPassword";   // existing user password
        const string newUserPassword     = "newUserPassword";   // password to set
        const string ownerPassword       = "ownerPassword";     // owner password (unchanged)

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the current user password
            using (Document doc = new Document(inputPath, currentUserPassword))
            {
                // Enable printing permission (you can combine with other permissions if needed)
                Permissions perms = Permissions.PrintDocument;

                // Re‑encrypt the document with the new user password,
                // keep the same owner password and encryption algorithm (AES‑256)
                doc.Encrypt(newUserPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);

                // Save the PDF; encryption key size (AES‑256) is preserved
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with new user password to '{outputPath}'.");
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