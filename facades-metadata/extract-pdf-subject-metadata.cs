// Extract PDF Subject Metadata to Text File
//
// Shows how to open a PDF with Aspose.Pdf.Facades.PdfFileInfo, read the Subject metadata property,
// and write it to a plain text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "Subject.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable; wrap it in a using block.
            using (PdfFileInfo info = new PdfFileInfo(pdfPath))
            {
                // Retrieve the Subject metadata; fallback to empty string if null.
                string subject = info.Subject ?? string.Empty;

                // Write the subject text to a file.
                File.WriteAllText(outputPath, subject);
            }

            Console.WriteLine($"Subject written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}