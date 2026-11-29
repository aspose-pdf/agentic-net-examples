using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string txtPath = "DatesInfo.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // PdfFileInfo implements IDisposable; wrap it in a using block.
        using (PdfFileInfo info = new PdfFileInfo(pdfPath))
        {
            // Extract creation and modification dates.
            // The properties are strings, so use them directly with a fallback.
            string creationDate = info.CreationDate ?? "N/A";
            string modificationDate = info.ModDate ?? "N/A";

            // Build the output text.
            string output = $"CreationDate: {creationDate}{Environment.NewLine}" +
                            $"ModDate: {modificationDate}{Environment.NewLine}";

            // Write the dates to a text file.
            File.WriteAllText(txtPath, output);
        }

        Console.WriteLine($"Dates saved to '{txtPath}'.");
    }
}
