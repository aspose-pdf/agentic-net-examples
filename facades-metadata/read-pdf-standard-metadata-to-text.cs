// Read PDF Standard Metadata with PdfFileInfo
//
// Loads a PDF using Aspose.Pdf.Facades.PdfFileInfo, extracts the standard metadata fields (title,
// author, subject, etc.) and writes them to a separate text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "SeparateMetadata.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileInfo can be instantiated with the file path – it loads the PDF internally.
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPath);

        // Write the standard metadata properties that are actually exposed by PdfFileInfo.
        using (StreamWriter writer = new StreamWriter(outputPath, false))
        {
            writer.WriteLine($"Title: {pdfInfo.Title}");
            writer.WriteLine($"Author: {pdfInfo.Author}");
            writer.WriteLine($"Subject: {pdfInfo.Subject}");
            writer.WriteLine($"Keywords: {pdfInfo.Keywords}");
            writer.WriteLine($"Creator: {pdfInfo.Creator}");
            writer.WriteLine($"Producer: {pdfInfo.Producer}");
            writer.WriteLine($"CreationDate: {pdfInfo.CreationDate}");
            // PdfFileInfo does not expose ModificationDate or Trapped properties.
            // If you need those values, use DocumentInfo via the Document class instead.
        }

        Console.WriteLine($"Metadata written to '{outputPath}'.");
    }
}
