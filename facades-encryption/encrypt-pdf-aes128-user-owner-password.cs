// Encrypt PDF with User and Owner Password using AES‑128
//
// Loads a PDF, checks if it has an edit (owner) password, then encrypts the document with user
// password "u5" and owner password "o5" using AES‑128 encryption and saves the output.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // required as per task specification

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "editPwdAES.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Check if the PDF has an edit (owner) password
        PdfFileInfo fileInfo = new PdfFileInfo(inputPath);
        Console.WriteLine($"Has edit password: {fileInfo.HasEditPassword}");

        // Load, encrypt, and save the PDF
        using (Document doc = new Document(inputPath))
        {
            // Define permissions (example: allow printing and content extraction)
            Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

            // Encrypt with user password "u5", owner password "o5", using AES 128-bit
            doc.Encrypt("u5", "o5", perms, CryptoAlgorithm.AESx128);

            // Save the encrypted PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Encrypted PDF saved as '{outputPath}'.");
    }
}