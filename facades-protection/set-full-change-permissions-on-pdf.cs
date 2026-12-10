// Set Full Change Permissions on a PDF and Save
//
// Loads a PDF, applies the highest level of change privileges using Aspose.Pdf security APIs with
// AES‑256 encryption, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security; // Permissions enum lives in this namespace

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

        // Load the PDF document
        Document doc = new Document(inputPath);

        // "ChangeAllowLevel = 3" corresponds to the highest level of change privileges.
        // The Permissions enum does not expose an "All" member. Combine every flag that exists
        // in the version you are compiling against to achieve the same effect.
        Permissions perms = Permissions.PrintDocument |
                             Permissions.ModifyContent |
                             Permissions.ExtractContent |
                             Permissions.ModifyTextAnnotations |
                             Permissions.FillForm |
                             Permissions.ExtractContentWithDisabilities |
                             Permissions.AssembleDocument |
                             Permissions.PrintingQuality;

        // Apply the permissions. Empty strings are used for user/owner passwords (no password protection).
        // AES‑256 encryption is used because it is the recommended modern algorithm.
        doc.Encrypt("", "", perms, CryptoAlgorithm.AESx256);

        // Save the modified PDF
        doc.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
