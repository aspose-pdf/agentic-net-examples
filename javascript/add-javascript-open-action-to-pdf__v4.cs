// Add JavaScript Open Action to PDF
//
// Shows how to load a PDF with Aspose.Pdf, assign a JavaScript action that changes the viewer's
// background color when the document opens, and save the modified file.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // required for JavascriptAction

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
            // Load the PDF inside a using block for deterministic disposal.
            using (Document doc = new Document(inputPath))
            {
                // Assign a JavaScript action that runs when the document is opened.
                // This script changes the viewer's background color to yellow.
                doc.OpenAction = new JavascriptAction("app.backgroundColor = color.yellow;");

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
