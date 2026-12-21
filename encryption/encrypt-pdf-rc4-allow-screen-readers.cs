// Encrypt PDF with RC4 128-bit and Allow Screen Readers
//
// The example opens an existing PDF without a password, encrypts it using RC4 128‑bit encryption,
// applies a permission that only allows screen readers, and saves the result as
// "noPwdAllowScreen.pdf".
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "noPwdAllowScreen.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the PDF (no password required)
        using (Document doc = new Document(inputPath))
        {
            // Permissions mask – allow screen readers only
            Permissions perms = Permissions.ExtractContentWithDisabilities;

            // Empty user password means the file can be opened without a password
            string userPassword = string.Empty;   // no password required to open
            string ownerPassword = "owner123";   // owner password (can be any value)

            // Encrypt with RC4 128‑bit using the permissions mask
            doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.RC4x128);

            // Save the encrypted PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
    }
}
