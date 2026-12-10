// Add JavaScript Open Action to PDF
//
// Shows how to load a PDF with Aspose.Pdf, assign a JavaScript action that runs when the document
// opens, and save the updated file.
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
            // Assign a JavaScript action that runs when the document is opened.
            // The script shows an alert dialog.
            string js = "app.alert('Document opened');";
            doc.OpenAction = new JavascriptAction(js);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with JavaScript action to '{outputPath}'.");
    }
}
