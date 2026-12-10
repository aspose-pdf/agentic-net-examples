// Add Document-Level JavaScript to PDF
//
// Loads an existing PDF, embeds a reusable JavaScript utility function at the document level using
// the OpenAction property, and saves the modified file.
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
        const string outputPath = "output_with_script.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document pdfDoc = new Document(inputPath))
        {
            // Define a reusable JavaScript utility function at document level.
            // Assign it to OpenAction so the script is embedded in the PDF.
            pdfDoc.OpenAction = new JavascriptAction(
                "function util(){ app.alert('Utility function executed'); }"
            );

            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with document-level script to '{outputPath}'.");
    }
}