// Restrict PDF Permissions to Printing Only
//
// The example loads a PDF, encrypts it with permissions that forbid all actions except printing,
// and saves the modified document.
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
        const string outputPath = "modified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set permissions: forbid everything except printing
            Permissions permissions = Permissions.PrintDocument;
            // Encrypt the document with the desired permissions (no user password, default owner password)
            doc.Encrypt(string.Empty, null, permissions, CryptoAlgorithm.AESx256);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
