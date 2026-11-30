using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string summaryPath = "summary.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Bind the PDF file to PdfFileInfo to access its metadata
        PdfFileInfo fileInfo = new PdfFileInfo();
        fileInfo.BindPdf(pdfPath);

        // Retrieve the password type (e.g., None, User, Owner)
        var passwordType = fileInfo.PasswordType;

        // Prepare a simple text summary
        string summary = $"Password Type: {passwordType}";

        // Write the summary to a text file
        File.WriteAllText(summaryPath, summary);

        Console.WriteLine($"Summary written to '{summaryPath}'.");
    }
}