// Encrypt PDF and Set Copy Permission with Aspose.Pdf
//
// Demonstrates loading a PDF, applying encryption with an owner password, and configuring
// permissions to allow content modification and copying, then saving the protected document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "final.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with the core API
        Document doc = new Document(inputPath);

        // Configure permissions:
        //   - ModifyContent corresponds to allowing changes (similar to ChangeAllowLevel)
        //   - ExtractContent enables copy (AllowCopy)
        Permissions perms = Permissions.ModifyContent | Permissions.ExtractContent;

        // Apply encryption and the permission set. An empty user password means the PDF can be opened
        // without a password, while the owner password protects the privilege settings.
        doc.Encrypt("", "owner-pass", perms, CryptoAlgorithm.AESx256);

        // Save the secured PDF
        doc.Save(outputPath);

        Console.WriteLine($"Secured PDF saved to '{outputPath}'.");
    }
}
