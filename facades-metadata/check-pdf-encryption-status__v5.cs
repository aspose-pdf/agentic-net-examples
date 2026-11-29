using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "EncryptionFlag.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        bool isEncrypted;
        // PdfFileInfo implements IDisposable; wrap in using for deterministic disposal
        using (PdfFileInfo fileInfo = new PdfFileInfo(pdfPath))
        {
            isEncrypted = fileInfo.IsEncrypted;
        }

        // Write the boolean result to a text file
        File.WriteAllText(outputPath, isEncrypted.ToString());

        Console.WriteLine($"Encryption status ({isEncrypted}) written to '{outputPath}'.");
    }
}