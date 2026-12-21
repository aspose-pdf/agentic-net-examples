// Open a PDF with user password "user5", then encrypt it using AESx128 without setting any
// privileges, and save as "user5AES.pdf".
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
        const string inputPath = "input.pdf";          // path to the source PDF
        const string outputPath = "user5AES.pdf";      // encrypted output file
        const string userPassword = "user5";           // password to open the source PDF
        const string ownerPassword = "";               // owner password (can be empty)

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF with the user password inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath, userPassword))
        {
            // No special permissions – use a zero value of the Permissions enum
            Permissions noPermissions = (Permissions)0;
            doc.Encrypt(userPassword, ownerPassword, noPermissions, CryptoAlgorithm.AESx128);

            // Save the encrypted PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Encrypted PDF saved as '{outputPath}'.");
    }
}
