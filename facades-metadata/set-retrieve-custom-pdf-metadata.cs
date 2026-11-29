using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "ConfidentialLevel.txt";
        const string metaKey = "ConfidentialLevel";
        const string metaValue = "High";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Error: PDF file not found at '{inputPdfPath}'.");
            return;
        }

        // Load PDF file information (no Document needed)
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath);

        // Set custom metadata entry
        pdfInfo.SetMetaInfo(metaKey, metaValue);

        // Retrieve the metadata we just set
        string extractedValue = pdfInfo.GetMetaInfo(metaKey);

        // Write the extracted metadata to a text file
        try
        {
            File.WriteAllText(outputTxtPath, extractedValue ?? string.Empty);
            Console.WriteLine($"Metadata '{metaKey}' saved to '{outputTxtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write metadata to file: {ex.Message}");
        }
    }
}