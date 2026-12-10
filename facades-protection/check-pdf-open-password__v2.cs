// Check if PDF Requires Open Password
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileInfo to determine whether a PDF is encrypted
// and therefore needs an open password, then writes the result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "needsOpenPwd.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // PdfFileInfo provides metadata about a PDF without loading the full document.
            PdfFileInfo fileInfo = new PdfFileInfo(inputPdfPath);

            // If the PDF is encrypted, an open password is required to access its contents.
            bool needsOpenPassword = fileInfo.IsEncrypted;

            // Write the result ("True" or "False") to the output text file.
            File.WriteAllText(outputTxtPath, needsOpenPassword.ToString());

            Console.WriteLine($"Password requirement written to '{outputTxtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}