// Disable Copying While Enabling Printing in PDF
//
// Demonstrates how to protect a PDF with Aspose.Pdf by allowing printing and disabling content
// extraction (copying) using encryption and permission settings.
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
        const string outputPath = "output_protected.pdf";
        const string userPassword = "";          // allow opening without password
        const string ownerPassword = "owner123"; // owner password to control permissions

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Enable printing, disable copying (content extraction)
        Permissions permissions = Permissions.PrintDocument;

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Encrypt using AES‑256 with the specified permissions
        doc.Encrypt(userPassword, ownerPassword, permissions, CryptoAlgorithm.AESx256);

        // Save the protected PDF
        doc.Save(outputPath);

        Console.WriteLine($"Protected PDF saved to '{outputPath}' (printing enabled, copying disabled).");
    }
}
