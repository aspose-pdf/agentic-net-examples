// Validate PDF File Using PdfFileInfo
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, verify its validity via the
// IsPdfFile property, and write the verification result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "PdfValidity.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable, so wrap it in a using block.
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
            {
                bool isValid = pdfInfo.IsPdfFile; // Checks whether the file is a valid PDF.

                // Prepare verification message.
                string message = isValid
                    ? $"The file '{Path.GetFileName(inputPath)}' is a valid PDF."
                    : $"The file '{Path.GetFileName(inputPath)}' is NOT a valid PDF.";

                // Write the result to PdfValidity.txt.
                File.WriteAllText(outputPath, message);
                Console.WriteLine($"Verification result written to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}