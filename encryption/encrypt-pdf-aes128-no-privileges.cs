// Encrypt a PDF with user password "u3" and owner password "o3" AESx128 without modifying
// privileges, then save as "noPrivAES.pdf".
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
        const string outputPath = "noPrivAES.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the source PDF
        using (Document doc = new Document(inputPath))
        {
            // Combine all permission flags to keep the default (full) privileges
            Permissions perms = Permissions.PrintDocument |
                                 Permissions.ModifyContent |
                                 Permissions.ExtractContent |
                                 Permissions.ModifyTextAnnotations |
                                 Permissions.FillForm |
                                 Permissions.ExtractContentWithDisabilities |
                                 Permissions.AssembleDocument |
                                 Permissions.PrintingQuality;

            // Set encryption: user password "u3", owner password "o3",
            // keep full privileges, use AES 128‑bit
            doc.Encrypt("u3", "o3", perms, CryptoAlgorithm.AESx128);

            // Save the encrypted PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Encrypted PDF saved as '{outputPath}'.");
    }
}
