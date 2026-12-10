// Add Pages with Text to Encrypted PDF
//
// Demonstrates opening a password‑protected PDF, adding two new pages, inserting text on each page,
// and saving the result as a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "EncryptedJ.pdf";
        const string outputPath = "EncryptedJTwo.pdf";
        const string password   = "def456";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the encrypted PDF by providing the user password.
        using (Document doc = new Document(inputPath, password))
        {
            // Add first new page and insert text.
            Page pageOne = doc.Pages.Add();
            TextFragment tfOne = new TextFragment("Secret One");
            pageOne.Paragraphs.Add(tfOne);

            // Add second new page and insert text.
            Page pageTwo = doc.Pages.Add();
            TextFragment tfTwo = new TextFragment("Secret Two");
            pageTwo.Paragraphs.Add(tfTwo);

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF as '{outputPath}'.");
    }
}