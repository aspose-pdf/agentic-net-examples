// Set PDF Permissions to Allow Only Document Assembly
//
// The example loads a PDF, encrypts it with an owner password and a permission that forbids all
// actions except document assembly (page insert/delete/rotate), then saves the protected file.
//
// Aspose.PDF for .NET 26.11.0 example (Protection), compile-tested before publishing.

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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Forbid all actions and allow only change level 1 (page insert/delete/rotate).
            // In the core API this is represented by the AssembleDocument permission.
            Permissions permissions = Permissions.AssembleDocument;

            // Apply the permissions. An empty user password keeps the file openable,
            // while the owner password protects the restrictions.
            doc.Encrypt(string.Empty, "ownerPassword", permissions, CryptoAlgorithm.AESx128);

            // Save the resulting PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Privileged PDF saved to '{outputPath}'.");
    }
}
