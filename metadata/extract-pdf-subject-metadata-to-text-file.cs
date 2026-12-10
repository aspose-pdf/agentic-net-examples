// Extract PDF Subject Metadata to Text File
//
// Demonstrates how to load a PDF with Aspose.Pdf, read the Subject property from the document's
// metadata, and write it to a plain text file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string txtPath = "Subject.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve the Subject metadata; fallback to empty string if null
            string subject = doc.Info.Subject ?? string.Empty;

            // Write the subject text to a file
            File.WriteAllText(txtPath, subject);
        }

        Console.WriteLine($"Subject saved to '{txtPath}'.");
    }
}