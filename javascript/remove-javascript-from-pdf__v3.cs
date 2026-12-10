// Remove JavaScript from PDF
//
// Loads a PDF, enumerates any embedded JavaScript actions via Document.JavaScript.Keys, removes
// each script, and saves the cleaned PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document actually contains JavaScript entries
            if (doc.JavaScript != null && doc.JavaScript.Keys.Count > 0)
            {
                // JavaScriptCollection.Keys returns a collection of script names.
                // Create a copy of the keys to avoid modifying the collection while iterating.
                var scriptNames = doc.JavaScript.Keys.Cast<string>().ToList();

                // Remove each JavaScript entry using the supported Remove method
                foreach (string name in scriptNames)
                {
                    doc.JavaScript.Remove(name);
                }
            }

            // Save the cleaned PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
