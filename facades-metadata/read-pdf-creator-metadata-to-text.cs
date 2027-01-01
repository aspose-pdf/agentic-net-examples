// Read PDF Creator Metadata and Save to Text File
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, retrieve the Creator metadata
// property, and write that value to a plain text file.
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
        const string outputTxt = "CreatorInfo.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // PdfFileInfo provides access to document-level metadata such as Creator.
        using (PdfFileInfo info = new PdfFileInfo(pdfPath))
        {
            string creator = info.Creator ?? string.Empty;

            // Write the Creator value to a text file.
            File.WriteAllText(outputTxt, creator);
        }

        Console.WriteLine($"Creator information saved to '{outputTxt}'.");
    }
}