// Extract and Sort Font Names from PDF
//
// Shows how to retrieve all fonts used in a PDF with Aspose.Pdf, sort the font names
// alphabetically, and write the sorted list to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "SortedFonts.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        using (var doc = new Document(inputPdfPath))
        {
            // Retrieve all fonts via FontUtilities (Document.Fonts does not exist)
            Font[] fonts = doc.FontUtilities.GetAllFonts();

            var fontNames = fonts
                .Select(f => f.FontName)
                .Where(name => !string.IsNullOrEmpty(name))
                .Distinct()
                .ToList();

            // Sort alphabetically, case‑insensitive
            fontNames.Sort(StringComparer.OrdinalIgnoreCase);

            // Write the sorted list to a text file
            File.WriteAllLines(outputTxtPath, fontNames);
        }

        Console.WriteLine($"Sorted font list saved to '{outputTxtPath}'.");
    }
}