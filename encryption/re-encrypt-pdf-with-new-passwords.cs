// Re‑encrypt PDF with New User and Owner Passwords (AES‑128)
//
// Opens an existing password‑protected PDF, applies new user and owner passwords using AES‑128
// encryption, sets full permissions, and saves the re‑encrypted document.
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security; // Permissions enum resides in this namespace in newer versions

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "reEncrypted.pdf";
        const string oldUserPassword = "userOld";
        const string newUserPassword = "userNew";
        const string newOwnerPassword = "ownerNew";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the existing PDF with the old user password
            using (Document doc = new Document(inputPath, oldUserPassword))
            {
                // Combine all available permission flags to keep the document fully usable
                Permissions perms = Permissions.PrintDocument |
                                      Permissions.ModifyContent |
                                      Permissions.ExtractContent |
                                      Permissions.ModifyTextAnnotations |
                                      Permissions.FillForm |
                                      Permissions.ExtractContentWithDisabilities |
                                      Permissions.AssembleDocument |
                                      Permissions.PrintingQuality;

                // Re‑encrypt with new passwords using AES‑128
                doc.Encrypt(newUserPassword, newOwnerPassword, perms, CryptoAlgorithm.AESx128);

                // Save the re‑encrypted PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Re‑encrypted PDF saved to '{outputPath}'.");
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
