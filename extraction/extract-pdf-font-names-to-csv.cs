// Extract Font Names from PDF to CSV
//
// Demonstrates loading a PDF with Aspose.Pdf, retrieving all fonts used via
// Document.FontUtilities.GetAllFonts, and writing the font names to a CSV file.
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
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "fonts.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Retrieve all fonts used in the document. GetAllFonts returns Aspose.Pdf.Text.Font[]
            Font[] fonts = doc.FontUtilities.GetAllFonts();

            // Write font names to a CSV file (one name per line)
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
            {
                // Optional header
                writer.WriteLine("FontName");

                foreach (Font font in fonts)
                {
                    // Font.FontName holds the name of the font
                    writer.WriteLine(font.FontName);
                }
            }
        }

        Console.WriteLine($"Font list saved to '{outputCsvPath}'.");
    }
}
