// Encrypt PDF with RC4 and Enable Screen Reader Permission
//
// Loads a PDF, applies 128‑bit RC4 encryption with user and owner passwords, enables the
// ExtractContentWithDisabilities permission (allow screen readers), and saves the encrypted
// document.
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

        // Load the PDF document
        Document pdfDocument = new Document(inputPath);

        // Define permissions – allow screen readers (ExtractContentWithDisabilities)
        Permissions permissions = Permissions.ExtractContentWithDisabilities;

        // Encrypt the document using 128‑bit RC4 algorithm
        pdfDocument.Encrypt(userPassword, ownerPassword, permissions, CryptoAlgorithm.RC4x128);

        // Save the encrypted PDF
        pdfDocument.Save(outputPath);

        Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
    }
}