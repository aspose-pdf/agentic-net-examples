// Convert DJVU Image to PDF
//
// Demonstrates loading a DJVU file with DjvuLoadOptions and saving it as a PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Load option classes (e.g., DjvuLoadOptions) are in this namespace

class Program
{
    static void Main()
    {
        const string inputDjvuPath = "source.djvu";
        const string outputPdfPath = "converted.pdf";

        // Verify the source file exists
        if (!File.Exists(inputDjvuPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputDjvuPath}");
            return;
        }

        // Load the DJVU image using DjvuLoadOptions
        DjvuLoadOptions loadOptions = new DjvuLoadOptions();

        // Wrap the Document in a using block for deterministic disposal
        using (Document doc = new Document(inputDjvuPath, loadOptions))
        {
            // Save the loaded content as a PDF file
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"DJVU successfully converted to PDF: {outputPdfPath}");
    }
}
