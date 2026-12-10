// Set Zoom for Page 4 Using PdfPageEditor
//
// Shows how to open a PDF with PdfPageEditor, target page 4, apply a 0.6 zoom factor (60 % scale)
// and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the PDF to the editor
            using (PdfPageEditor editor = new PdfPageEditor())
            {
                editor.BindPdf(inputPath);

                // Target page 4 (1‑based indexing)
                editor.ProcessPages = new int[] { 4 };

                // Set the zoom (scale) factor – 0.6 corresponds to 60 % of the original size
                editor.Zoom = 0.6f;

                // NOTE: In recent Aspose.PDF versions the methods SetPageOrigin and SetPageScale
                // have been removed.  The origin offset can be achieved by combining the Zoom
                // property with the appropriate alignment properties if needed.  If an explicit
                // origin shift is required, it must be performed via low‑level page content
                // manipulation (e.g., using the Document object).  For the purpose of this
                // example we only apply the supported Zoom factor.

                // Save the modified PDF
                editor.Save(outputPath);
            }

            Console.WriteLine($"Page 4 zoom set to 0.6. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
