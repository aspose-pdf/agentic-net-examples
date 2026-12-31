// Encrypt PDF with RC4 and Allow Screen Readers
//
// Demonstrates how to encrypt a PDF using 128‑bit RC4, set user and owner passwords, and enable the
// screen‑reader permission with Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Define permissions – allow screen readers
        Permissions permissions = Permissions.ExtractContentWithDisabilities;

        // Apply RC4 encryption with a 128‑bit key
        doc.Encrypt(userPassword, ownerPassword, permissions, CryptoAlgorithm.RC4x128);

        // Save the encrypted PDF
        doc.Save(outputPath);

        Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
    }
}
