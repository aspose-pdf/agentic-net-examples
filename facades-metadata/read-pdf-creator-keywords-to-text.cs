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

        // Load PDF metadata using PdfFileInfo (facade API)
        using (PdfFileInfo info = new PdfFileInfo(pdfPath))
        {
            // Retrieve Creator and Keywords; fallback to empty string if null
            string creator = info.Creator ?? string.Empty;
            string keywords = info.Keywords ?? string.Empty;

            // Combine the two values
            string combined = $"Creator: {creator}{Environment.NewLine}Keywords: {keywords}";

            // Write the combined text to a file
            File.WriteAllText(outputPath, combined);
        }

        Console.WriteLine($"Creator and Keywords saved to '{outputPath}'.");
    }
}