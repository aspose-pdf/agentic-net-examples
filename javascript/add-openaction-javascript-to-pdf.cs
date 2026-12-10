// Add OpenAction JavaScript to PDF with Aspose.Pdf
//
// The example loads a PDF, enumerates any existing JavaScript entries, adds a new script as the
// document's OpenAction, and saves the modified file.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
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
            // List existing JavaScript keys and their scripts
            Console.WriteLine("Existing JavaScript keys:");
            foreach (string key in doc.JavaScript.Keys)
            {
                string existingScript = doc.JavaScript[key];
                Console.WriteLine($"- {key}: {existingScript}");
            }

            // Define the JavaScript code to add
            string script = "app.alert('Hello from Aspose.Pdf!');";

            // Assign the script to the document's OpenAction (the supported way to add a script)
            doc.OpenAction = new JavascriptAction(script);
            Console.WriteLine("Added JavaScript as document OpenAction.");

            // Save the modified PDF while the Document is still alive
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
