// Add Document-Level JavaScript to PDF
//
// Shows how to load a PDF, add a named document‑level JavaScript entry, set an OpenAction to run
// the script on opening, and save the modified file.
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
        const string scriptKey  = "InitScript";
        const string script     = "app.alert('Document opened');";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a document‑level JavaScript entry using the indexer (no Add method exists)
            doc.JavaScript[scriptKey] = script;

            // Optionally set the script to run automatically when the document is opened
            // (OpenAction is a single script; the named entry above can be invoked from other scripts)
            doc.OpenAction = new JavascriptAction(script);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with JavaScript to '{outputPath}'.");
    }
}
