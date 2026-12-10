// Add Pages and Text to Encrypted PDF
//
// Demonstrates opening a password‑protected PDF, adding two new pages, inserting text fragments on
// each page, and saving the modified document as a new file.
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
        const string inputPath  = "EncryptedG.pdf";
        const string outputPath = "EncryptedGTwo.pdf";
        const string password   = "key123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the encrypted PDF providing the user password.
        using (Document doc = new Document(inputPath, password))
        {
            // Add first new page and insert text.
            Page page1 = doc.Pages.Add();
            TextFragment tf1 = new TextFragment("Secure One");
            // Position the text near the top-left of the page (optional).
            tf1.Position = new Position(50, 750);
            page1.Paragraphs.Add(tf1);

            // Add second new page and insert text.
            Page page2 = doc.Pages.Add();
            TextFragment tf2 = new TextFragment("Secure Two");
            tf2.Position = new Position(50, 750);
            page2.Paragraphs.Add(tf2);

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}