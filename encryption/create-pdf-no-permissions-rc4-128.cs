// Create a DocumentPrivilege forbidding all rights, encrypt PDF with user "u2" and owner "o2"
// RC4x128, then save as "privForbidAll.pdf".
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "privForbidAll.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page (optional, ensures the PDF is not empty)
            doc.Pages.Add();

            // Encrypt with user password "u2", owner password "o2", no permissions, RC4x128
            Permissions noPermissions = (Permissions)0; // no rights granted
            doc.Encrypt("u2", "o2", noPermissions, CryptoAlgorithm.RC4x128);

            // Save the encrypted PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
    }
}