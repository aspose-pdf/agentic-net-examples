// Convert PostScript to PDF using PsLoadOptions
//
// Demonstrates loading a PostScript file with default font handling via PsLoadOptions and
// converting it to a PDF document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // All Aspose.Pdf types, including PsLoadOptions, are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "input.ps";
        const string outputPath = "output.pdf";

        // Verify the PostScript file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PostScript file using PsLoadOptions.
        // No FontsFolders are specified, so default font handling is used.
        PsLoadOptions loadOptions = new PsLoadOptions();

        // Wrap the Document in a using block for deterministic disposal (lifecycle rule).
        using (Document doc = new Document(inputPath, loadOptions))
        {
            // Save the document as PDF. Document.Save(string) without SaveOptions writes PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PostScript file converted and saved as PDF: '{outputPath}'");
    }
}