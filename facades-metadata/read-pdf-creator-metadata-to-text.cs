// Read PDF Creator Metadata and Save to Text File
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, retrieve the Creator metadata
// property, and write it to a plain text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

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

        try
        {
            // PdfFileInfo implements IDisposable, so use a using block for deterministic disposal
            using (PdfFileInfo info = new PdfFileInfo())
            {
                // Bind the PDF file to the PdfFileInfo object
                info.BindPdf(pdfPath);

                // Read the Creator metadata property
                string creator = info.Creator ?? string.Empty;

                // Write the creator value to a text file
                File.WriteAllText(outputTxt, creator);
            }

            Console.WriteLine($"Creator information saved to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}