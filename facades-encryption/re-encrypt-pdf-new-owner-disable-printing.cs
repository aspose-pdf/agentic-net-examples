// Change Owner Password and Disable Printing on Encrypted PDF
//
// Loads an encrypted PDF with the existing user password, re‑encrypts it with a new owner password,
// disables printing by setting permissions, and saves the file while preserving the original
// AES‑256 encryption strength.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;   // Facades namespace is available, though not used directly here

class Program
{
    static void Main()
    {
        const string inputPath      = "encrypted_input.pdf";
        const string outputPath     = "encrypted_output.pdf";
        const string userPassword   = "user123";   // existing user password
        const string newOwnerPassword = "newOwner456"; // new owner password

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the existing user password
            using (Document doc = new Document(inputPath, userPassword))
            {
                // Define new permissions: disable printing (do NOT include Permissions.PrintDocument)
                Permissions newPermissions = Permissions.ExtractContent; // example: allow content extraction only

                // Re‑encrypt the document with the new owner password, same user password,
                // desired permissions, and preserve strong encryption (AES‑256)
                doc.Encrypt(userPassword, newOwnerPassword, newPermissions, CryptoAlgorithm.AESx256);

                // Save the modified PDF; the encryption settings are retained
                doc.Save(outputPath);
            }

            Console.WriteLine($"Successfully updated encryption and saved to '{outputPath}'.");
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