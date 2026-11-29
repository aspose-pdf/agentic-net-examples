using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "KeywordsAdded.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF file information using the Facades API
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
            {
                // Set the Keywords metadata
                pdfInfo.Keywords = "Finance,2023";

                // Save the updated PDF to a new file
                pdfInfo.Save(outputPath);
            }

            Console.WriteLine($"Keywords added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}