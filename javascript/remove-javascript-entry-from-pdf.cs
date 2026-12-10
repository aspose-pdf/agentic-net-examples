// Remove Specific JavaScript Entry from PDF
//
// Loads a PDF with Aspose.Pdf, lists all JavaScript entries, removes the entry named
// "ObsoleteScript" if it exists, and saves the modified document.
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
            // List all JavaScript entry names (keys) present in the document
            Console.WriteLine("JavaScript entries in the PDF:");
            if (doc.JavaScript != null)
            {
                foreach (string key in doc.JavaScript.Keys)
                {
                    string script = doc.JavaScript[key];
                    Console.WriteLine($"- {key}: {script}");
                }
            }

            // Remove the specific JavaScript entry named "ObsoleteScript" if it exists
            if (doc.JavaScript != null && doc.JavaScript.Keys.Contains("ObsoleteScript"))
            {
                doc.JavaScript.Remove("ObsoleteScript");
                Console.WriteLine("Removed JavaScript entry: ObsoleteScript");
            }
            else
            {
                Console.WriteLine("JavaScript entry 'ObsoleteScript' not found.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
