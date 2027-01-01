// Set and Verify PDF Author Metadata using PdfFileInfo
//
// Demonstrates loading a PDF with PdfFileInfo, setting the Author metadata, saving the document,
// reading the value back, and recording the verification result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string checkFilePath = "AuthorCheck.txt";
        const string newAuthor     = "John Doe";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // -----------------------------------------------------------------
        // 1. Load the PDF with PdfFileInfo, set the Author metadata and save.
        // -----------------------------------------------------------------
        using (PdfFileInfo pdfInfo = new PdfFileInfo())
        {
            // Bind the existing PDF file.
            pdfInfo.BindPdf(inputPdfPath);

            // Set the Author property.
            pdfInfo.Author = newAuthor;

            // Save the modified PDF to a new file.
            pdfInfo.Save(outputPdfPath);
        }

        // -----------------------------------------------------------------
        // 2. Verify that the Author was written correctly.
        // -----------------------------------------------------------------
        string verifiedAuthor;
        using (PdfFileInfo pdfInfo = new PdfFileInfo())
        {
            pdfInfo.BindPdf(outputPdfPath);
            verifiedAuthor = pdfInfo.Author;
        }

        bool authorMatches = string.Equals(verifiedAuthor, newAuthor, StringComparison.Ordinal);

        // -----------------------------------------------------------------
        // 3. Record the verification result in AuthorCheck.txt.
        // -----------------------------------------------------------------
        using (StreamWriter writer = new StreamWriter(checkFilePath, false))
        {
            writer.WriteLine($"Expected Author: {newAuthor}");
            writer.WriteLine($"Actual Author  : {verifiedAuthor}");
            writer.WriteLine($"Verification   : {(authorMatches ? "PASS" : "FAIL")}");
        }

        Console.WriteLine($"Author verification result written to '{checkFilePath}'.");
    }
}