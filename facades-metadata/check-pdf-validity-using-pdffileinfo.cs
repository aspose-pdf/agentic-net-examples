// Check PDF Validity Using PdfFileInfo
//
// Demonstrates loading a PDF with PdfFileInfo, checking the IsPdfFile property, and writing the
// validation result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "ValidityCheck.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable; wrap it in a using block.
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
            {
                // Check whether the file is a valid PDF.
                bool isPdf = pdfInfo.IsPdfFile;

                // Prepare result text.
                string result = isPdf ? "Valid PDF file." : "Invalid PDF file.";

                // Write the result to a text file.
                File.WriteAllText(outputTxt, result);

                Console.WriteLine($"Validity check completed. Result saved to '{outputTxt}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}