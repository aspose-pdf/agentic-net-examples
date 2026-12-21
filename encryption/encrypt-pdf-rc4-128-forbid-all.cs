// Encrypt PDF with RC4 128‑bit and forbid all permissions
//
// Shows how to load a PDF, apply RC4 128‑bit encryption with user and owner passwords, and disable
// all document permissions, then save the protected file.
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
        const string outputPath = "betaGamma.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // No permissions granted – forbid all operations
                Permissions perms = (Permissions)0; // equivalent to "no privileges"

                // Encrypt with RC4 128‑bit, user password "beta", owner password "gamma"
                doc.Encrypt("beta", "gamma", perms, CryptoAlgorithm.RC4x128);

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
