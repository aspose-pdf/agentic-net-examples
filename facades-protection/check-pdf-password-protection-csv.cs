// Check PDF for Password Protection and Export Result to CSV
//
// Loads a PDF, uses Aspose.Pdf.Facades.PdfFileInfo to detect if the document is encrypted
// (password‑protected), and writes the file name and protection status to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF file path
        const string pdfPath = "input.pdf";
        // Output CSV file path
        const string csvPath = "result.csv";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Obtain file information using PdfFileInfo (Facades API)
        PdfFileInfo info = new PdfFileInfo(pdfPath);

        // PdfFileInfo does not have IsPasswordProtected; use IsEncrypted to detect protection
        bool isPasswordProtected = info.IsEncrypted;

        // Write result to CSV (simple two‑column format)
        try
        {
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                // Header
                writer.WriteLine("File,IsPasswordProtected");
                // Data row
                writer.WriteLine($"{Path.GetFileName(pdfPath)},{isPasswordProtected}");
            }

            Console.WriteLine($"Result written to '{csvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing CSV: {ex.Message}");
        }
    }
}