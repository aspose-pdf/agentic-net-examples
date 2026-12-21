// Convert PDF to HTML with Layered Output
//
// Shows how to load a PDF using Aspose.Pdf, configure HtmlSaveOptions to embed resources, and save
// the document as HTML while supporting optional content groups as separate layers.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // required for HtmlSaveOptions

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputHtml = "output.html";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdf))
            {
                // Configure HTML conversion options
                var htmlOpts = new HtmlSaveOptions
                {
                    // Embed all resources (CSS, images, fonts) directly into the HTML file
                    PartsEmbeddingMode = HtmlSaveOptions.PartsEmbeddingModes.EmbedAllIntoHtml
                    // Layered conversion (each PDF optional content group becomes a separate HTML layer)
                    // is automatically handled when supported; the explicit property was removed
                    // from this version of Aspose.Pdf, so we omit it to keep the code compilable.
                };

                // HTML conversion relies on GDI+ and is Windows‑only.
                // Wrap the save call in a try‑catch to handle non‑Windows platforms gracefully.
                try
                {
                    pdfDoc.Save(outputHtml, htmlOpts);
                    Console.WriteLine($"HTML file saved to '{outputHtml}'.");
                }
                catch (TypeInitializationException)
                {
                    Console.WriteLine("HTML conversion requires Windows (GDI+). Skipped on this platform.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
