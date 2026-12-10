// List JavaScript Keys and Add OpenAction Script to PDF
//
// Shows how to load a PDF, enumerate its existing JavaScript entries, add a new OpenAction
// JavaScript that alerts each key, and save the updated document using Aspose.Pdf.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // List existing JavaScript keys (script names) in the document
            Console.WriteLine("Existing JavaScript keys:");
            if (doc.JavaScript != null)
            {
                foreach (string key in doc.JavaScript.Keys)
                {
                    string script = doc.JavaScript[key];
                    Console.WriteLine($"- {key}: {script}");
                }
            }

            // Add a new JavaScript action that iterates over all script names
            // and displays each one using an alert dialog.
            string listKeysScript = @"
var names = this.getDocumentJavaScriptNames();
for (var i = 0; i < names.length; i++) {
    app.alert('JavaScript key: ' + names[i]);
}
";
            // Assign the script to the document's OpenAction so it runs when the PDF is opened.
            doc.OpenAction = new JavascriptAction(listKeysScript);

            // Save the modified PDF. Save() is called inside the using block
            // so the Document remains alive until the operation completes.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
