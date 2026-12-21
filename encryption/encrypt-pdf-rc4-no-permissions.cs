// Open a PDF with user password "user6", then encrypt it using RC4x128 without setting any
// privileges, and save as "user6RC4.pdf".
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
        const string inputPath = "input.pdf";      // source PDF
        const string outputPath = "user6RC4.pdf"; // encrypted result
        const string userPassword = "user6";      // password to open the source
        const string ownerPassword = "owner6";    // owner password for encryption

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF with the user password, then encrypt with RC4x128 and no permissions.
        using (Document doc = new Document(inputPath, userPassword))
        {
            // No privileges = (Permissions)0 (all bits cleared)
            doc.Encrypt(userPassword, ownerPassword, (Permissions)0, CryptoAlgorithm.RC4x128);
            doc.Save(outputPath);
        }

        Console.WriteLine($"Encrypted PDF saved as '{outputPath}'.");
    }
}
