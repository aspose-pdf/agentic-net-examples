// Add Document-Level JavaScripts to PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, adding two document‑level JavaScript actions
// identified by keys, and saving the modified file.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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
            // Add first document‑level JavaScript with key "ScriptA"
            doc.JavaScript["ScriptA"] = "app.alert('This is Script A');";

            // Add second document‑level JavaScript with key "ScriptB"
            doc.JavaScript["ScriptB"] = "app.alert('This is Script B');";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with JavaScripts to '{outputPath}'.");
    }
}
