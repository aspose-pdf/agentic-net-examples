// Convert First PDF Page to SVG
//
// Shows how to load a PDF, extract its first page into a new document, and save that page as a
// single SVG image using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputSvg = "first_page.svg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the source PDF
            using (Document srcDoc = new Document(inputPdf))
            {
                // Create a new document that will contain only the first page
                Document firstPageDoc = new Document();
                // Add a copy of the first page (pages are 1‑based in Aspose.Pdf)
                firstPageDoc.Pages.Add(srcDoc.Pages[1]);

                // Configure SVG save options (no page range properties exist on SvgSaveOptions)
                SvgSaveOptions svgOptions = new SvgSaveOptions();

                // Save the single‑page document as SVG
                firstPageDoc.Save(outputSvg, svgOptions);
            }

            Console.WriteLine($"First page saved as SVG to '{outputSvg}'.");
        }
        catch (TypeInitializationException)
        {
            // SVG conversion relies on GDI+ and is Windows‑only
            Console.WriteLine("SVG conversion requires Windows (GDI+). Skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
