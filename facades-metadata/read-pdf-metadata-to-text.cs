// Read PDF Metadata and Save to Text File
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, extract the Subject, Author,
// and Keywords metadata fields, and write the combined information to a text file.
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
        const string outputPath = "CombinedMeta.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load PDF metadata using PdfFileInfo (facade API)
        PdfFileInfo info = new PdfFileInfo(pdfPath);

        // Retrieve metadata fields (null‑safe)
        string subject = info.Subject ?? string.Empty;
        string author = info.Author ?? string.Empty;
        string keywords = info.Keywords ?? string.Empty;

        // Combine the values into a single string
        string combined = $"Subject: {subject}{Environment.NewLine}" +
                          $"Author: {author}{Environment.NewLine}" +
                          $"Keywords: {keywords}{Environment.NewLine}";

        // Write the combined metadata to a text file
        try
        {
            File.WriteAllText(outputPath, combined);
            Console.WriteLine($"Metadata written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write file: {ex.Message}");
        }
    }
}