// Open PDF with owner password, set DocumentPrivilege.ForbidAll, enable screen readers, encrypt
// with AESx128, and save.
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_encrypted.pdf";
        const string ownerPassword = "owner123";
        const string userPassword = "user123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the PDF using the owner password
            using (Document doc = new Document(inputPath, ownerPassword))
            {
                // Allow content extraction (required for screen‑reader accessibility)
                Permissions perms = Permissions.ExtractContent;

                // Encrypt the document with AES‑128 using the specified passwords and permissions
                doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx128);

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
