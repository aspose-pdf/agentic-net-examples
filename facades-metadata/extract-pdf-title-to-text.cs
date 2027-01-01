// Extract PDF Title Metadata to Text File
//
// Shows how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, read the document's Title metadata,
// and write the value to a text file.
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
        const string outputPath = "TitleOutput.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Load PDF metadata using PdfFileInfo (facade API)
            PdfFileInfo fileInfo = new PdfFileInfo(pdfPath);

            // Read the Title property; it may be null if not set
            string title = fileInfo.Title ?? string.Empty;

            // Write the title to a text file
            File.WriteAllText(outputPath, title);

            Console.WriteLine($"Title extracted and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}