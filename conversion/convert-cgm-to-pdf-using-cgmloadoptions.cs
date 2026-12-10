// Convert CGM to PDF using CgmLoadOptions
//
// Demonstrates how to load a CGM file with CgmLoadOptions and save it as a PDF using Aspose.Pdf.
// Includes basic file existence checking and deterministic disposal of the Document object.
//
// Aspose.PDF for .NET 26.11.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.cgm";
        const string outputPath = "output.pdf";

        // Verify that the source CGM file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Load the CGM using CgmLoadOptions (CGM is input‑only)
        CgmLoadOptions loadOptions = new CgmLoadOptions();

        // Wrap the Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath, loadOptions))
        {
            // Save the loaded content as a PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"CGM converted to PDF: {outputPath}");
    }
}