// Decrypt PDF with Owner Password
//
// Demonstrates opening an encrypted PDF using the owner password, removing its encryption, and
// saving the result as an unprotected PDF file.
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
        const string outputPath = "decrypted1.pdf";
        const string ownerPassword = "owner1";

        if (!File.Exists(encryptedPath))
        {
            Console.Error.WriteLine($"File not found: {encryptedPath}");
            return;
        }

        try
        {
            // Open the encrypted PDF, supplying the owner password.
            using (Document doc = new Document(encryptedPath, ownerPassword))
            {
                // Remove all encryption.
                doc.Decrypt();

                // Save the unprotected PDF.
                doc.Save(outputPath);
            }

            Console.WriteLine($"Decrypted PDF saved to '{outputPath}'.");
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