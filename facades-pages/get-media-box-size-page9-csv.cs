// Get Media Box Size of Page 9 and Export to CSV
//
// Loads a PDF, retrieves the MediaBox dimensions of page 9, calculates width and height, and writes
// the values to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "page9_dimensions.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document using the core Document model (no Facade needed).
        Document doc = new Document(inputPdfPath);

        // Ensure the document has at least 9 pages.
        if (doc.Pages.Count < 9)
        {
            Console.Error.WriteLine("The PDF does not contain a page 9.");
            return;
        }

        // The MediaBox of a page is exposed directly via the MediaBox property.
        // It returns an Aspose.Pdf.Rectangle.
        Aspose.Pdf.Rectangle mediaBox = doc.Pages[9].MediaBox;

        // Calculate width and height from the rectangle coordinates.
        double width  = mediaBox.URX - mediaBox.LLX;
        double height = mediaBox.URY - mediaBox.LLY;

        // Write the dimensions to a CSV file.
        using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
        {
            writer.WriteLine("Width,Height");
            writer.WriteLine($"{width},{height}");
        }

        Console.WriteLine($"Media box dimensions of page 9 written to '{outputCsvPath}'.");
    }
}
