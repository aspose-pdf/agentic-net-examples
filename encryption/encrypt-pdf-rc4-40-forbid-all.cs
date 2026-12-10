// Encrypt PDF with RC4 40‑bit and forbid all permissions
//
// The example loads a PDF, applies encryption using RC4 40‑bit with user and owner passwords,
// forbids all permissions, and saves the encrypted file.
//
// Aspose.PDF for .NET 26.11.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security; // Permissions enum lives here

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "encrypted.pdf";
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // No permissions – forbid everything
                Permissions perms = (Permissions)0; // equivalent to "no rights"

                // Encrypt using RC4 40‑bit algorithm
                doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.RC4x40);

                // Save the encrypted PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
