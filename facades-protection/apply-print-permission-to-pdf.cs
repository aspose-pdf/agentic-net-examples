using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "secured.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create a privilege object with all permissions disabled
        DocumentPrivilege privilege = DocumentPrivilege.ForbidAll;
        // Enable only printing
        privilege.AllowPrint = true;

        // Apply the privilege to the PDF and save the secured file
        PdfFileSecurity security = new PdfFileSecurity();
        // SetPrivilege requires input file, output file, and the privilege object
        security.SetPrivilege(inputPath, outputPath, privilege);

        Console.WriteLine($"Secured PDF saved to '{outputPath}'.");
    }
}
