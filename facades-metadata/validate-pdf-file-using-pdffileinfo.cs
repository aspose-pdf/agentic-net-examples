// Validate PDF File Using PdfFileInfo
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, check its IsPdfFile property
// to verify validity, and write the verification result to a text file.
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
        const string resultPath = "PdfValidity.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable, so wrap it in a using block.
            using (PdfFileInfo pdfInfo = new PdfFileInfo(pdfPath))
            {
                bool isPdf = pdfInfo.IsPdfFile;

                // Prepare verification message.
                string message = isPdf
                    ? $"The file '{Path.GetFileName(pdfPath)}' is a valid PDF."
                    : $"The file '{Path.GetFileName(pdfPath)}' is NOT a valid PDF.";

                // Write the result to a text file.
                File.WriteAllText(resultPath, message);

                Console.WriteLine($"Verification result written to '{resultPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}