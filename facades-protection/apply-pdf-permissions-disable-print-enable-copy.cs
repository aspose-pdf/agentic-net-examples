// Apply PDF Permissions: Enable Copy, Disable Print
//
// Demonstrates loading a PDF, setting security permissions to allow content extraction while
// disabling printing, and saving the protected document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF document.
        Document doc = new Document(inputPath);

        // Define the permissions you want to apply.
        // Allow copying (content extraction) but do NOT allow printing.
        Permissions permissions = Permissions.ExtractContent; // copy enabled
        // Do NOT include Permissions.PrintDocument to keep printing disabled.

        // Apply the permissions using the Document.Encrypt method.
        // Empty strings are used for user/owner passwords so the file can be opened without a password.
        doc.Encrypt("", "", permissions, CryptoAlgorithm.AESx256);

        // Save the secured PDF.
        doc.Save(outputPath);

        Console.WriteLine($"Secured PDF saved to '{outputPath}'.");
    }
}
