// Check PDF Validity and Update Creator Metadata
//
// Demonstrates loading a PDF with PdfFileInfo, verifying it is a PDF, changing the Creator metadata
// field, saving the updated file, and writing the verification results to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string resultTxtPath = "CreatorCheck.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load PDF file information using PdfFileInfo (implements IDisposable)
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath))
            {
                // Verify that the file is a PDF
                bool isPdf = pdfInfo.IsPdfFile;

                // Change the Creator field
                pdfInfo.Creator = "MyAppCreator";

                // Save the PDF with the updated metadata (optional, overwrites original)
                pdfInfo.Save(outputPdfPath);

                // Write verification results to a text file
                using (StreamWriter writer = new StreamWriter(resultTxtPath, false))
                {
                    writer.WriteLine($"IsPdfFile: {isPdf}");
                    writer.WriteLine($"Creator: {pdfInfo.Creator}");
                }

                Console.WriteLine($"Results written to '{resultTxtPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}