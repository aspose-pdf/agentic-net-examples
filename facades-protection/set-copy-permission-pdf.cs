using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Start with all privileges forbidden
        DocumentPrivilege privilege = DocumentPrivilege.ForbidAll;

        // Enable the copy permission
        privilege.AllowCopy = true;

        // Apply the privilege settings via the PdfFileSecurity facade
        PdfFileSecurity security = new PdfFileSecurity();
        // SetPrivilege expects file paths (string), not a Document instance
        security.SetPrivilege(inputPath, outputPath, privilege);

        Console.WriteLine($"PDF saved with copy permission to '{outputPath}'.");
    }
}