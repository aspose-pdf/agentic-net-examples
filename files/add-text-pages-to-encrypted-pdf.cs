// Add Text Pages to Encrypted PDF
//
// Opens a password‑protected PDF, adds three new pages each containing a text fragment, and saves
// the modified document as a new PDF file.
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
        const string inputPath  = "EncryptedE.pdf";
        const string outputPath = "SecureThreePages.pdf";
        const string password   = "12345";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the encrypted PDF using the user password.
        using (Document doc = new Document(inputPath, password))
        {
            // Add three new pages and insert text on each.
            for (int i = 1; i <= 3; i++)
            {
                // Add a blank page to the document.
                doc.Pages.Add();

                // Retrieve the newly added page (pages are 1‑based).
                Page page = doc.Pages[doc.Pages.Count];

                // Create the appropriate text for the page.
                string pageText = i switch
                {
                    1 => "Page One",
                    2 => "Page Two",
                    _ => "Page Three"
                };

                // Add the text fragment to the page.
                TextFragment tf = new TextFragment(pageText);
                page.Paragraphs.Add(tf);
            }

            // Save the modified document as a new PDF file.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}