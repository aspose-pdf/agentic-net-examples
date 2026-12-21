// Encrypt PDF for Screen Readers with AES‑128
//
// Demonstrates creating a PDF, granting screen‑reader permission, encrypting it with user and owner
// passwords using AES‑128, and saving the result.
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "privScreenReaders.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a simple page with some text (optional, just to have content)
            Page page = doc.Pages.Add();
            page.Paragraphs.Add(new TextFragment("Sample PDF with screen reader permission."));

            // Define permissions – include ExtractContentWithDisabilities to allow screen readers
            Permissions perms = Permissions.PrintDocument |
                                 Permissions.ModifyContent |
                                 Permissions.ExtractContent |
                                 Permissions.ExtractContentWithDisabilities;

            // Encrypt the document with user "u1", owner "o1" using AES‑128
            doc.Encrypt("u1", "o1", perms, CryptoAlgorithm.AESx128);

            // Save the encrypted PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved encrypted PDF with screen‑reader privilege to '{outputPath}'.");
    }
}
