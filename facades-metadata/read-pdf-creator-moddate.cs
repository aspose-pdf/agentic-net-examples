// Extract PDF Creator and Modification Date to Text File
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, read the Creator and ModDate
// metadata, and write them to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "CreatorModInfo.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo info = new PdfFileInfo())
        {
            // Bind the PDF file to the PdfFileInfo object.
            info.BindPdf(inputPdfPath);

            // Read the Creator and ModDate properties.
            string creator = info.Creator ?? string.Empty;
            // ModDate is a string in PdfFileInfo; no need to call ToString with a format.
            string modDate = info.ModDate ?? string.Empty;

            // Combine the two pieces of information.
            string combined = $"Creator: {creator}{Environment.NewLine}ModDate: {modDate}";

            // Write the combined string to a text file.
            File.WriteAllText(outputTxtPath, combined);
        }

        Console.WriteLine($"Creator and modification date saved to '{outputTxtPath}'.");
    }
}
