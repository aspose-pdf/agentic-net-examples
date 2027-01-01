// Read PDF Subject Metadata and Save to Text File
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades, retrieve the Subject metadata property,
// and write it to a text file.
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
        const string outputPath = "SubjectOutput.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load PDF metadata using PdfFileInfo from Aspose.Pdf.Facades
        PdfFileInfo pdfInfo = new PdfFileInfo(pdfPath);

        // Retrieve the Subject property (may be null)
        string subject = pdfInfo.Subject ?? string.Empty;

        // Write the subject text to a file
        try
        {
            File.WriteAllText(outputPath, subject);
            Console.WriteLine($"Subject saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing subject: {ex.Message}");
        }
    }
}