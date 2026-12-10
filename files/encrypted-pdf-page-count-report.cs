// Generate Page Count Report from Encrypted PDF
//
// Demonstrates how to open a password‑protected PDF with Aspose.Pdf, retrieve its total page count,
// and create a new PDF that displays this count.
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
        const string encryptedPath = "EncryptedC.pdf";
        const string password = "pass";
        const string reportPath = "EncryptedCountReport.pdf";

        if (!File.Exists(encryptedPath))
        {
            Console.Error.WriteLine($"File not found: {encryptedPath}");
            return;
        }

        // Open the encrypted PDF with the supplied password
        using (Document encryptedDoc = new Document(encryptedPath, password))
        {
            // Retrieve total page count (Pages collection is 1‑based)
            int pageCount = encryptedDoc.Pages.Count;

            // Create a new PDF document to hold the report
            using (Document reportDoc = new Document())
            {
                // Add a blank page
                Page page = reportDoc.Pages.Add();

                // Create a text fragment displaying the page count
                TextFragment tf = new TextFragment($"Total pages: {pageCount}");
                tf.TextState.FontSize = 14;
                tf.TextState.Font = FontRepository.FindFont("Arial");
                tf.Position = new Position(100, 700); // place near top-left

                // Add the text fragment to the page
                page.Paragraphs.Add(tf);

                // Save the report PDF
                reportDoc.Save(reportPath);
            }
        }

        Console.WriteLine($"Report saved to '{reportPath}'.");
    }
}