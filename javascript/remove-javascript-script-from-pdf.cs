// Remove JavaScript Script from PDF by Key
//
// Demonstrates loading a PDF with Aspose.Pdf, checking for a JavaScript entry by its key, removing
// it if present, and saving the updated document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string scriptKey  = "ScriptB";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the JavaScript collection exists and check for the key via the Keys collection
            if (doc.JavaScript != null && doc.JavaScript.Keys.Contains(scriptKey))
            {
                doc.JavaScript.Remove(scriptKey);
                Console.WriteLine($"Removed script with key \"{scriptKey}\".");
            }
            else
            {
                Console.WriteLine($"No script found with key \"{scriptKey}\".");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to \"{outputPath}\".");
    }
}
