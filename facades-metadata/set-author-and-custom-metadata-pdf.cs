using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "AuthorDept.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load PDF metadata using PdfFileInfo (facade API)
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
            {
                // Set standard Author metadata
                pdfInfo.Author = "John Doe";

                // Add custom metadata entry: Dept = Finance
                pdfInfo.SetMetaInfo("Dept", "Finance");

                // Save the updated PDF to a new file
                pdfInfo.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with updated metadata to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}