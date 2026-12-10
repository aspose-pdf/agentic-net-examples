using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "SubjectOutput.txt";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF metadata using PdfFileInfo (no IDisposable)
        PdfFileInfo fileInfo = new PdfFileInfo(inputPdf);

        // Retrieve the Subject property; fallback to empty string if null
        string subject = fileInfo.Subject ?? string.Empty;

        // Write the subject text to the output file
        try
        {
            File.WriteAllText(outputTxt, subject);
            Console.WriteLine($"Subject written to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write subject: {ex.Message}");
        }
    }
}