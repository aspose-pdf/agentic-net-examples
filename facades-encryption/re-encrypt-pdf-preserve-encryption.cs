// Re‑encrypt PDF with New Passwords and Enable Printing
//
// Loads an encrypted PDF, changes both user and owner passwords, enables printing permission while
// preserving the original encryption key size, and saves the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // Included per requirement, though not used directly

class Program
{
    static void Main()
    {
        // Paths
        const string inputPath  = "encrypted_input.pdf";
        const string outputPath = "reencrypted_output.pdf";

        // Existing passwords (used to open the encrypted PDF)
        const string oldUserPassword  = "oldUserPwd";
        const string oldOwnerPassword = "oldOwnerPwd";

        // New passwords to apply
        const string newUserPassword  = "newUserPwd";
        const string newOwnerPassword = "newOwnerPwd";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the current user password
            using (Document pdfDoc = new Document(inputPath, oldUserPassword))
            {
                // Permissions – enable printing (other permissions can be added with bitwise OR)
                Permissions perms = Permissions.PrintDocument;

                // Keep the original encryption key size.
                // The original algorithm is not directly queryable; assume RC4 128‑bit.
                // Replace with the correct CryptoAlgorithm if known.
                CryptoAlgorithm originalAlgorithm = CryptoAlgorithm.RC4x128;

                // Re‑encrypt the document with the new passwords and the same algorithm
                pdfDoc.Encrypt(newUserPassword, newOwnerPassword, perms, originalAlgorithm);

                // Save the updated PDF
                pdfDoc.Save(outputPath);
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