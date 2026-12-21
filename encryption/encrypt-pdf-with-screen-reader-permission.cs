// Encrypt PDF with RC4 and Screen Reader Permission
//
// The example opens an existing PDF, applies password protection using RC4 128‑bit encryption,
// enables the screen‑reader permission, and saves the encrypted document.
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security; // Permissions and CryptoAlgorithm are defined here

class Program
{
    static void Main()
    {
        const string inputPath      = "input.pdf";
        const string encryptedPath  = "encrypted.pdf";
        const string userPassword   = "user123";
        const string ownerPassword  = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set permissions: enable screen‑reader access (extract content with disabilities)
            Permissions perms = Permissions.ExtractContentWithDisabilities;

            // Encrypt with RC4 128‑bit algorithm
            doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.RC4x128);

            // Save the encrypted PDF
            doc.Save(encryptedPath);
        }

        Console.WriteLine($"Encrypted PDF saved to '{encryptedPath}'.");
    }
}
