using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "CreatorModInfo.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF file information using PdfFileInfo (Facades API)
        using (PdfFileInfo info = new PdfFileInfo())
        {
            // Associate the PDF file with the PdfFileInfo instance
            info.BindPdf(inputPdf);

            // Retrieve Creator and ModDate metadata (fallback to "Unknown" if missing)
            string creator = !string.IsNullOrEmpty(info.Creator) ? info.Creator : "Unknown";
            // ModDate is a string in PdfFileInfo, not a nullable DateTime
            string modDate = !string.IsNullOrEmpty(info.ModDate) ? info.ModDate : "Unknown";

            // Combine the metadata into a single string
            string combined = $"Creator: {creator}{Environment.NewLine}ModDate: {modDate}";

            // Write the combined information to a text file
            File.WriteAllText(outputTxt, combined);
        }

        Console.WriteLine($"Metadata written to '{outputTxt}'.");
    }
}
