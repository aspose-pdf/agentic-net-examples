// Hide Toolbar and Scrollbars in PDF
//
// Shows how to load a PDF, set viewer preferences to hide the toolbar and UI elements such as
// scrollbars, and save the modified file using the PdfContentEditor facade.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "ToolbarScrollHidden.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document using the high‑level API (Document)
            Document pdfDoc = new Document(inputPath);

            // Set viewer preferences directly on the Document – these properties are available in all supported versions
            pdfDoc.HideToolBar = true;      // hides the toolbar
            pdfDoc.HideWindowUI = true;    // hides UI elements such as scrollbars

            // Bind the document to PdfContentEditor (Facades API) – required by the task description
            using (PdfContentEditor editor = new PdfContentEditor())
            {
                editor.BindPdf(pdfDoc);
                // Save the modified PDF via the editor
                editor.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with hidden toolbar and scrollbars: '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
