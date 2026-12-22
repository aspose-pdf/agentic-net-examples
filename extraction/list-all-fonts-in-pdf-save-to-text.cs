// List the fonts returned by Document.FontUtilities.GetAllFonts for a local PDF, and save
// FontNames.txt.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";          // path to the local PDF
        const string outputPath = "FontNames.txt";   // output text file

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block to ensure proper disposal (rule: document-disposal-with-using)
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve all fonts used in the document. GetAllFonts returns Aspose.Pdf.Text.Font[]
            Font[] fonts = doc.FontUtilities.GetAllFonts();

            // Extract only the font names
            string[] fontNames = new string[fonts.Length];
            for (int i = 0; i < fonts.Length; i++)
            {
                fontNames[i] = fonts[i].FontName;
            }

            // Write the font names to a text file
            File.WriteAllLines(outputPath, fontNames);
        }

        Console.WriteLine($"Font list saved to '{outputPath}'.");
    }
}