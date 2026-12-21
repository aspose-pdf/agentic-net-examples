// Encrypt PDF with AES-128 and forbid all permissions
//
// The example opens an existing PDF, applies AES-128 encryption with no user or owner password,
// disables all document permissions, and saves the result as a new file.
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
        const string inputPath = "input.pdf";
        const string outputPath = "noPwdForbidAll.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the PDF (no password required)
            using (Document doc = new Document(inputPath))
            {
                // Forbid all permissions – use a zero value of the Permissions enum
                Permissions perms = (Permissions)0;

                // Encrypt with AES 128‑bit (empty passwords keep it password‑less)
                doc.Encrypt(string.Empty, string.Empty, perms, CryptoAlgorithm.AESx128);

                // Save the encrypted PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Encrypted PDF saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
