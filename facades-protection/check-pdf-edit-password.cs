// Check PDF Edit Password Using PdfFileInfo
//
// Demonstrates how to bind a PDF to a PdfFileInfo object, evaluate whether it has an edit (owner)
// password, and write the result to a plain‑text file.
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
        const string outputPath = "hasEditPassword.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind the PDF file to a PdfFileInfo instance
        PdfFileInfo pdfInfo = new PdfFileInfo();
        pdfInfo.BindPdf(pdfPath);

        // Check whether the PDF has an edit (owner) password
        bool hasEditPassword = pdfInfo.HasEditPassword;

        // Store the result as plain text
        File.WriteAllText(outputPath, hasEditPassword.ToString());

        Console.WriteLine($"HasEditPassword: {hasEditPassword}");
        Console.WriteLine($"Result written to: {outputPath}");
    }
}