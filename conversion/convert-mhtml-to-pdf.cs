// Convert MHTML to PDF using Aspose.Pdf
//
// Demonstrates loading an MHTML file with MhtLoadOptions and saving it as a PDF document using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Document, MhtLoadOptions, etc.

class Program
{
    static void Main()
    {
        const string inputMhtml = "input.mhtml";
        const string outputPdf  = "output.pdf";

        // Verify the source file exists
        if (!File.Exists(inputMhtml))
        {
            Console.Error.WriteLine($"Input file not found: {inputMhtml}");
            return;
        }

        try
        {
            // Load the MHTML file using MhtLoadOptions
            MhtLoadOptions loadOptions = new MhtLoadOptions();

            // Wrap the Document in a using block for deterministic disposal
            using (Document doc = new Document(inputMhtml, loadOptions))
            {
                // Save the loaded document as PDF (default format)
                doc.Save(outputPdf);
            }

            Console.WriteLine($"MHTML successfully converted to PDF: {outputPdf}");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during loading or saving
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}