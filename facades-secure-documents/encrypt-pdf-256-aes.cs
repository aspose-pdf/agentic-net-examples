// Encrypt PDF with 256‑bit AES and Set Permissions
//
// Shows how to load a PDF, apply 256‑bit AES encryption with user and owner passwords, define print
// and content‑extraction permissions, and save the encrypted document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades secure documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Define permissions to allow printing and content extraction
                Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

                // Encrypt with 256‑bit AES using the CryptoAlgorithm enum
                doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);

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