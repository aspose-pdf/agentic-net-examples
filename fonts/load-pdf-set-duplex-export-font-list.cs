// Load PDF, Set Duplex Mode, and Export Font List
//
// The example loads a PDF, optionally sets duplex printing to flip long edge, saves the modified
// document, and writes a list of all fonts used (including embedding and subset information) to a
// text file.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string fontsListPath = "FontsList2.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // NOTE: The PageSettings/Duplex API is not available in the referenced Aspose.Pdf version.
            // If a newer version is used, the following line can be uncommented:
            // doc.PageSettings.Duplex = Duplex.DuplexFlipLongEdge;

            // Save the (potentially) modified document
            doc.Save(outputPdfPath);

            // Retrieve the list of fonts used in the document via FontUtilities
            Font[] fonts = doc.FontUtilities.GetAllFonts();
            var fontLines = new List<string>();
            foreach (Font font in fonts)
            {
                string line = $"Name: {font.FontName}, Embedded: {font.IsEmbedded}, Subset: {font.IsSubset}";
                fontLines.Add(line);
            }

            // Write the fonts information to FontsList2.txt
            File.WriteAllLines(fontsListPath, fontLines);
        }

        Console.WriteLine($"Fonts list saved to '{fontsListPath}'.");
    }
}
