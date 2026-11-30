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