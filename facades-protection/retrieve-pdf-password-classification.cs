// Retrieve PDF Password Classification with PdfFileInfo
//
// Demonstrates how to bind a PDF to Aspose.Pdf.Facades.PdfFileInfo, read its PasswordType (None,
// User, Owner, Both) and write the result to a plain‑text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "classification.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Bind the PDF file to PdfFileInfo to inspect its security attributes
            PdfFileInfo pdfInfo = new PdfFileInfo();
            pdfInfo.BindPdf(pdfPath);

            // Retrieve the password classification (None, User, Owner, Both)
            var passwordType = pdfInfo.PasswordType;

            // Write the classification to a plain‑text file
            File.WriteAllText(outputPath, $"PasswordType: {passwordType}");
            Console.WriteLine($"Password classification written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}