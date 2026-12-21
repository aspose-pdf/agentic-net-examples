// Decrypt Encrypted PDF Using Owner Password
//
// Demonstrates loading a password‑protected PDF with the owner password, decrypting it, and saving
// the unprotected version using Aspose.Pdf.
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
        const string decryptedPath = "decrypted.pdf";
        const string ownerPassword = "owner123";

        if (!File.Exists(encryptedPath))
        {
            Console.Error.WriteLine($"File not found: {encryptedPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the owner password (passed as the password argument)
            using (Document doc = new Document(encryptedPath, ownerPassword))
            {
                // Decrypt the document; Decrypt() takes no parameters
                doc.Decrypt();

                // Save the decrypted PDF
                doc.Save(decryptedPath);
            }

            Console.WriteLine($"Decrypted PDF saved to '{decryptedPath}'.");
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