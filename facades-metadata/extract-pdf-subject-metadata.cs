// Extract PDF Subject Metadata to Text File
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, read the Subject metadata,
// and save it to a plain text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string txtPath = "Subject.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable, so wrap it in a using block
            using (PdfFileInfo pdfInfo = new PdfFileInfo(pdfPath))
            {
                // Retrieve the Subject metadata; fallback to empty string if null
                string subject = pdfInfo.Subject ?? string.Empty;

                // Write the subject to a text file
                File.WriteAllText(txtPath, subject);

                Console.WriteLine($"Subject saved to '{txtPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}