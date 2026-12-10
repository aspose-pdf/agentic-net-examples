// Add Document-Level JavaScript to PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, attaching a document‑level JavaScript action that
// calculates a checksum, and saving the modified file.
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
        const string outputPath = "output_with_js.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, add a document‑level JavaScript, and save.
        using (Document doc = new Document(inputPath))
        {
            // JavaScript that calculates the document checksum and shows it in an alert.
            string jsCode = "app.alert('Document checksum: ' + this.calculateChecksum());";
            // Assign the JavaScript to the document's OpenAction.
            doc.OpenAction = new JavascriptAction(jsCode);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with JavaScript to '{outputPath}'.");
    }
}
