// Retrieve PDF Password Type and Save to Text File
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades, read its PasswordType (None,
// UserPassword, OwnerPassword, Both), and write the result to a plain‑text file.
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
        const string outputPath = "password_type.txt";

        // Verify the PDF file exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load PDF file information using Aspose.Pdf.Facades
        PdfFileInfo fileInfo = new PdfFileInfo(pdfPath);

        // Retrieve the password type (None, UserPassword, OwnerPassword, Both)
        string passwordType = fileInfo.PasswordType.ToString();

        // Write the password type to a plain text file
        File.WriteAllText(outputPath, passwordType);

        Console.WriteLine($"Password type '{passwordType}' saved to '{outputPath}'.");
    }
}