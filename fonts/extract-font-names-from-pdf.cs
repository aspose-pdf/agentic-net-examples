using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "FontsList.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve all fonts used in the document
            var fonts = doc.FontUtilities.GetAllFonts();

            // Write each font name to the output text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (var fontInfo in fonts)
                {
                    // FontInfo provides the FontName property
                    writer.WriteLine(fontInfo.FontName);
                }
            }
        }

        Console.WriteLine($"Font list saved to '{outputPath}'.");
    }
}