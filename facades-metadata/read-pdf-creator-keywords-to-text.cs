// Read PDF Creator and Keywords and Save to Text File
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades, retrieve the Creator and Keywords
// metadata, and write the combined information to a text file.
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
        const string outputPath = "CreatorKeywords.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load PDF metadata using the Facades API
        using (PdfFileInfo pdfInfo = new PdfFileInfo(pdfPath))
        {
            // Retrieve Creator and Keywords; fallback to empty string if null
            string creator = pdfInfo.Creator ?? string.Empty;
            string keywords = pdfInfo.Keywords ?? string.Empty;

            // Combine the two values
            string combined = $"Creator: {creator}{Environment.NewLine}Keywords: {keywords}";

            // Write the combined text to a file
            File.WriteAllText(outputPath, combined);
        }

        Console.WriteLine($"Creator and Keywords saved to '{outputPath}'.");
    }
}