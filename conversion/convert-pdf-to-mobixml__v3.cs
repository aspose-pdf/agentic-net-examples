// Convert PDF to MobiXml with Aspose.Pdf
//
// Shows how to load a PDF document using Aspose.Pdf and save it as a MobiXml file by specifying
// SaveFormat.MobiXml.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Document, SaveFormat, etc.

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputMobiPath = "output.mobi";

        // Verify the source PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Save as MobiXml by specifying the non‑PDF SaveFormat enum.
                // Using the overload with SaveFormat ensures the output is not a PDF.
                pdfDoc.Save(outputMobiPath, SaveFormat.MobiXml);
            }

            Console.WriteLine($"MobiXml file created at '{outputMobiPath}'.");
        }
        catch (Exception ex)
        {
            // Handle any errors (e.g., corrupted PDF, permission issues)
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}