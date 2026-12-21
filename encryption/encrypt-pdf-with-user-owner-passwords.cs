// Encrypt a PDF with user password "alpha" and owner password "omega" AESx128 and a
// DocumentPrivilege with AllowScreenReaders enabled, then save as "alphaOmega.pdf".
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
        const string outputPath = "alphaOmega.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Define permissions: allow screen readers (ExtractContentWithDisabilities)
            Permissions perms = Permissions.ExtractContentWithDisabilities;

            // Encrypt the document with user password "alpha", owner password "omega",
            // the specified permissions, and AES‑128 encryption algorithm
            doc.Encrypt("alpha", "omega", perms, CryptoAlgorithm.AESx128);

            // Save the encrypted PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
    }
}
