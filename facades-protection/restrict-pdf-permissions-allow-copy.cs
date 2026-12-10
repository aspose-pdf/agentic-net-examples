// Restrict PDF Permissions and Allow Copy
//
// Loads a PDF, applies security that forbids all actions except content extraction (copy), and
// saves the updated document.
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
        const string outputPath = "updated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Define permissions: forbid everything then explicitly allow copy (ExtractContent)
        // Permissions is a flag enum – setting only ExtractContent means all other rights are denied.
        Permissions permissions = Permissions.ExtractContent;

        // Apply the permissions. Empty strings are used for user/owner passwords when no password protection is required.
        // Note: the correct parameter name for the algorithm is "cryptoAlgorithm" (not "algorithm").
        doc.Encrypt(userPassword: "", ownerPassword: "", permissions: permissions, cryptoAlgorithm: CryptoAlgorithm.AESx256);

        // Save the updated PDF
        doc.Save(outputPath);

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
