// Add JavaScript Open Action to PDF
//
// Demonstrates how to load a PDF with Aspose.Pdf, assign a JavaScript action that sets viewer
// preferences (zoom and full‑screen mode) to run on document open, and save the modified file.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // JavaScript executed when the PDF is opened.
                // Example: set zoom to 100% and open in full‑screen mode.
                string js = "this.zoom = 100; this.pageMode = 'FullScreen';";

                // Assign the JavaScriptAction to the document's OpenAction.
                doc.OpenAction = new JavascriptAction(js);

                // Save the modified PDF.
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with JavaScript action to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
