// Read PDF Modification Date and Save to Text File
//
// Shows how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, read the ModDate metadata, and write
// it to a text file for record keeping.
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
        const string outputPath = "ModificationDate.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // PdfFileInfo implements IDisposable; wrap it in a using block.
        using (PdfFileInfo info = new PdfFileInfo(pdfPath))
        {
            // ModDate is a string. Use null/empty check instead of HasValue/Value.
            string modDate = !string.IsNullOrEmpty(info.ModDate)
                ? info.ModDate
                : "No modification date";

            // Write the modification date to a text file.
            File.WriteAllText(outputPath, modDate);
        }

        Console.WriteLine($"Modification date written to '{outputPath}'.");
    }
}
