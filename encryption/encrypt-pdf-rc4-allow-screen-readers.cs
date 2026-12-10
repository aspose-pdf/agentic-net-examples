// Encrypt PDF with RC4 and Enable Screen Reader Permission
//
// The example opens an existing PDF without a password, applies RC4 128‑bit encryption, enables the
// ExtractContentWithDisabilities permission (allowing screen readers), and saves the result as a
// new file.
//
// Aspose.PDF for .NET 26.11.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security;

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
            // Set permissions: allow screen readers (ExtractContentWithDisabilities)
            Permissions perms = Permissions.ExtractContentWithDisabilities;

            // Encrypt with RC4x128, no user/owner passwords (empty strings)
            doc.Encrypt(string.Empty, string.Empty, perms, CryptoAlgorithm.RC4x128);

            // Save the encrypted PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Encrypted PDF saved as '{outputPath}'.");
    }
}