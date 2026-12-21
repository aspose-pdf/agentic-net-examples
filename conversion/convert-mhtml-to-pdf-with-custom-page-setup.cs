// Convert MHTML to PDF with Custom Page Setup
//
// Demonstrates loading an MHTML file using MhtLoadOptions to configure page size and margins, then
// saving the document as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputMhtml = "input.mht";
        const string outputPdf  = "output.pdf";

        if (!File.Exists(inputMhtml))
        {
            Console.Error.WriteLine($"File not found: {inputMhtml}");
            return;
        }

        // Configure page setup via MhtLoadOptions
        MhtLoadOptions loadOptions = new MhtLoadOptions();
        // PageInfo is read‑only, but its members can be modified.
        loadOptions.PageInfo.Width = 595;   // A4 width in points
        loadOptions.PageInfo.Height = 842;  // A4 height in points
        loadOptions.PageInfo.Margin = new MarginInfo
        {
            Top    = 36, // 0.5 inch = 36 points
            Bottom = 36,
            Left   = 36,
            Right  = 36
        };

        // Load the MHTML file with the specified options and save as PDF
        using (Document doc = new Document(inputMhtml, loadOptions))
        {
            doc.Save(outputPdf);
        }

        Console.WriteLine($"MHTML successfully converted to PDF: {outputPdf}");
    }
}
