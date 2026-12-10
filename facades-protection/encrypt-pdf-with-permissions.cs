// Encrypt PDF with Permissions Using Aspose.Pdf
//
// Loads a PDF, applies AES‑256 encryption with specific permissions (printing and content
// extraction), and saves the modified file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "modified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(inputPath))
        {
            // Define desired permissions (example: allow printing and content extraction)
            Aspose.Pdf.Permissions perms = Aspose.Pdf.Permissions.PrintDocument |
                                            Aspose.Pdf.Permissions.ExtractContent;

            // Apply encryption with AES‑256; no user/owner passwords are set (null)
            doc.Encrypt(null, null, perms, Aspose.Pdf.CryptoAlgorithm.AESx256);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}