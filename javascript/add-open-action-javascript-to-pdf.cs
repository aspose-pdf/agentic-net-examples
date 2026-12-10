// Add Open Action JavaScript to PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, adding a document‑level JavaScript action that alerts
// the current page number, and saving the modified file.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Document‑level JavaScript that shows the current page number when opened
            // (pageNum is zero‑based, so we add 1 for a user‑friendly display)
            string script = "app.alert('Current page number: ' + (this.pageNum + 1));";
            doc.OpenAction = new JavascriptAction(script);

            // Save the modified PDF (PDF format by default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with JavaScript to '{outputPath}'.");
    }
}
