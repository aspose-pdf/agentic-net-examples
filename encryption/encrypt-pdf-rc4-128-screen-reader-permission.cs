// Encrypt a PDF with user password "userW" and owner password "ownerW" RC4x128 and a
// DocumentPrivilege with AllowScreenReaders enabled, then save as "userWownerW.pdf".
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security; // Required for Permissions enum

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "userWownerW.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Allow only screen readers; other permissions are denied by default
                // In Aspose.Pdf the flag for screen‑reader access is ExtractContentWithDisabilities
                Permissions perms = Permissions.ExtractContentWithDisabilities;

                // Encrypt with RC4 128‑bit algorithm
                doc.Encrypt("userW", "ownerW", perms, CryptoAlgorithm.RC4x128);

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
