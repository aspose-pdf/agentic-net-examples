// Convert SVG to PDF with AdjustPageSize
//
// Shows how to load an SVG using SvgLoadOptions with AdjustPageSize enabled and save it directly as
// a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // All SaveOptions and LoadOptions are in this namespace

class Program
{
    static void Main()
    {
        const string svgPath   = "input.svg";
        const string pdfPath   = "output.pdf";

        if (!File.Exists(svgPath))
        {
            Console.Error.WriteLine($"SVG file not found: {svgPath}");
            return;
        }

        // Configure SVG loading options: adjust the PDF page size to match the SVG dimensions
        SvgLoadOptions loadOptions = new SvgLoadOptions
        {
            AdjustPageSize = true
        };

        // Load the SVG into a Document using the configured options
        using (Document doc = new Document(svgPath, loadOptions))
        {
            // Save the document as PDF (no special SaveOptions needed for PDF output)
            doc.Save(pdfPath);
        }

        Console.WriteLine($"SVG has been converted to PDF: {pdfPath}");
    }
}