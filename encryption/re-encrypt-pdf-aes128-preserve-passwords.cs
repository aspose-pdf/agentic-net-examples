// Load encrypted PDF, re-encrypt with Document.Encrypt using CryptoAlgorithm.AESx128 while
// preserving passwords, then save.
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security;

class Program
{
    static void Main()
    {
        const string inputPath = "encrypted_input.pdf";
        const string outputPath = "reencrypted_output.pdf";
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the existing encrypted PDF with the known user password
            using (Document doc = new Document(inputPath, userPassword))
            {
                // Define permissions using only members that exist in all supported versions
                Permissions perms = Permissions.PrintDocument |
                                    Permissions.ModifyContent |
                                    Permissions.ExtractContent |
                                    Permissions.AssembleDocument;

                // Re‑encrypt using the same passwords but AES‑128 algorithm
                doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx128);

                // Save the newly encrypted PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Re‑encrypted PDF saved to '{outputPath}'.");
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
