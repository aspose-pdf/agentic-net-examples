// Export PDF JavaScript Script to .js File
//
// Loads a PDF, extracts the JavaScript script identified by a specific key, writes it to a .js
// file, and saves the (potentially unchanged) PDF.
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
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string scriptKey = "ExpiryScript";
        const string scriptExportPath = "ExpiryScript.js";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Retrieve the JavaScript script by its key using the collection's Keys collection
            string script = null;
            if (doc.JavaScript != null && doc.JavaScript.Keys.Contains(scriptKey))
            {
                script = doc.JavaScript[scriptKey];
            }

            if (script == null)
            {
                Console.Error.WriteLine($"JavaScript with key \"{scriptKey}\" not found.");
            }
            else
            {
                // Export the script content to a .js file
                File.WriteAllText(scriptExportPath, script);
                Console.WriteLine($"Script exported to: {scriptExportPath}");
            }

            // Save the (potentially unchanged) PDF
            doc.Save(outputPdfPath);
            Console.WriteLine($"PDF saved to: {outputPdfPath}");
        }
    }
}
