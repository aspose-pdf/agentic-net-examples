// Encrypt PDF with User/Owner Passwords and Copy Permission
//
// The example loads an existing PDF, applies AES‑256 encryption with a user and owner password, and
// restricts permissions to allow only content extraction (copy). The encrypted document is then
// saved as a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "encrypted.pdf";
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            Document doc = new Document(inputPath);

            // Define the permissions – allow copying content only
            Permissions permissions = Permissions.ExtractContent; // copy content

            // Encrypt the document with user and owner passwords, the defined permissions and AES‑256 algorithm
            doc.Encrypt(userPassword, ownerPassword, permissions, CryptoAlgorithm.AESx256);

            // Save the encrypted PDF
            doc.Save(outputPath);

            Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
