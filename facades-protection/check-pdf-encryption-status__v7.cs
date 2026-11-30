using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "isEncrypted.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Load PDF file information using the Facades API
            PdfFileInfo pdfInfo = new PdfFileInfo(pdfPath);
            bool isEncrypted = pdfInfo.IsEncrypted;

            // Write the result to a text file
            File.WriteAllText(outputPath, isEncrypted.ToString());
            Console.WriteLine($"IsEncrypted = {isEncrypted} written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}