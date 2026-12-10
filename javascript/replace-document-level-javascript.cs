// Replace Document-Level JavaScript in a PDF
//
// Loads a PDF, sets a new document‑level JavaScript action, and saves the updated file.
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
        const string newScript = "app.alert('Updated ScriptA executed');";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf stores a single document‑level JavaScript action.
            // Replace (or add) the script with the updated version.
            doc.OpenAction = new JavascriptAction(newScript);

            // Save the modified PDF. Document.Save(string) always writes a PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated script to '{outputPath}'.");
    }
}
