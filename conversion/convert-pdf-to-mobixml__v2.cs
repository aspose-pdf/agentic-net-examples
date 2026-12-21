// Convert PDF to MobiXml using Aspose.Pdf
//
// Shows how to load a PDF file and save it as a MobiXml document with default settings using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.mobi.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Default options for MobiXml conversion
                MobiXmlSaveOptions mobiOpts = new MobiXmlSaveOptions();

                // Save as MobiXml; explicit SaveOptions are required for non‑PDF formats
                doc.Save(outputPath, mobiOpts);
            }

            Console.WriteLine($"MobiXml file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}