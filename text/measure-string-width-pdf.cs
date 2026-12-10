// Measure String Width in PDF with Aspose.Pdf
//
// Shows how to load a PDF, locate a font, measure the width of a string at a given font size, and
// write the measured value to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "string_width.txt";
        const string textToMeasure = "Sample text for measurement";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document (kept for completeness; the document itself is not needed for measuring)
        using (Document doc = new Document(pdfPath))
        {
            // Obtain a font via FontRepository. Fall back to a generic font if the preferred one is missing.
            Font font = FontRepository.FindFont("Times New Roman") ??
                        FontRepository.FindFont("Arial") ??
                        FontRepository.FindFont("Helvetica");

            if (font == null)
            {
                Console.Error.WriteLine("Unable to locate a suitable font.");
                return;
            }

            // Measure the width of the string. Font.MeasureString requires the font size as a second argument.
            const float fontSize = 12f;
            double width = font.MeasureString(textToMeasure, fontSize);

            // Write the measured width to a text file.
            File.WriteAllText(outputPath, $"Measured width: {width} points");
        }

        Console.WriteLine($"String width written to '{outputPath}'.");
    }
}
