// Encrypt PDF with RC4 128-bit without Changing Permissions
//
// Shows how to load a PDF, apply RC4 128‑bit encryption with user and owner passwords while keeping
// default permissions, and save the encrypted file.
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
        const string outputPath = "noPrivRC4.pdf";
        const string userPassword = "u4";
        const string ownerPassword = "o4";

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
                // Combine all permission flags to keep default privileges (full access)
                Permissions perms =
                    Permissions.PrintDocument |
                    Permissions.ModifyContent |
                    Permissions.ExtractContent |
                    Permissions.ModifyTextAnnotations |
                    Permissions.FillForm |
                    Permissions.ExtractContentWithDisabilities |
                    Permissions.AssembleDocument |
                    Permissions.PrintingQuality;

                // Encrypt using RC4 with a 128‑bit key
                doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.RC4x128);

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
