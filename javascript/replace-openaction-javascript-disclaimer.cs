// Replace PDF OpenAction JavaScript with Disclaimer
//
// Loads a PDF, removes any existing JavaScript open action, adds a new script that displays a
// disclaimer alert, and saves the modified document.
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

        // Load the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Remove any existing JavaScript open action
            if (doc.OpenAction is JavascriptAction)
            {
                doc.OpenAction = null;
            }

            // Add a new JavaScript open action that shows a disclaimer
            string script = "app.alert('Disclaimer: This document is confidential.');";
            doc.OpenAction = new JavascriptAction(script);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
