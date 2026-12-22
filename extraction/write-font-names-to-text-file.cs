// Extract Font Names from PDF and Save to Text File
//
// Loads a PDF document, retrieves all embedded fonts using Aspose.Pdf, and writes each font's name
// to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "FontNames.txt";

        // Verify the input PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document using the core Aspose.Pdf API
        using (var doc = new Document(inputPath))
        {
            // Retrieve all fonts via FontUtilities (Document.Fonts does not exist)
            Font[] fonts = doc.FontUtilities.GetAllFonts();

            // Prepare a list to hold the font names
            List<string> fontNames = new List<string>();

            // Iterate through the fonts collection; each item is Aspose.Pdf.Text.Font
            foreach (var font in fonts)
            {
                if (!string.IsNullOrEmpty(font.FontName))
                {
                    fontNames.Add(font.FontName);
                }
            }

            // Write all font names to the output text file
            File.WriteAllLines(outputPath, fontNames);
        }

        Console.WriteLine($"Font names have been written to '{outputPath}'.");
    }
}
