// Add Document-Level JavaScript to PDF
//
// Shows how to load a PDF with Aspose.Pdf, attach a document‑level JavaScript action that defines a
// global variable, and save the updated file.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a document‑level JavaScript that defines a global variable.
            // The script will be executed when the PDF is opened in a viewer that supports JavaScript.
            string js = "var globalVar = \"Hello, world!\";";
            doc.OpenAction = new JavascriptAction(js);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with document‑level script to '{outputPath}'.");
    }
}
