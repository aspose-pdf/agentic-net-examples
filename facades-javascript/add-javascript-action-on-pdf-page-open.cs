// Add JavaScript Open Action to PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, attaching a JavaScript open‑action that runs when the
// document is opened, and saving the modified file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades javascript), compile-tested before publishing.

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

        // Load the PDF using the high‑level Document API.
        Document doc = new Document(inputPath);

        // Add a JavaScript action that will be executed when the document is opened.
        // (Aspose.Pdf does not expose a direct page‑rotation event; the script can be
        //  used to react to rotation if invoked from other JavaScript code.)
        doc.OpenAction = new JavascriptAction("app.alert('Page rotated');");

        // Save the modified PDF.
        doc.Save(outputPath);

        Console.WriteLine($"PDF saved with JavaScript action to '{outputPath}'.");
    }
}
