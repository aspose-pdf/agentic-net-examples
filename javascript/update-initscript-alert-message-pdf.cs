// Update InitScript Alert Message in PDF
//
// Loads a PDF, reads the JavaScript entry named "InitScript", replaces the alert text, writes the
// modified script back, and saves the document.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_modified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the JavaScript associated with the key "InitScript"
            string script = doc.JavaScript["InitScript"];

            if (string.IsNullOrEmpty(script))
            {
                Console.WriteLine("InitScript not found in the document.");
            }
            else
            {
                // Locate the alert call and replace its message
                // Example pattern: app.alert('Original message');
                const string alertPrefix = "app.alert('";
                int startIdx = script.IndexOf(alertPrefix, StringComparison.Ordinal);
                if (startIdx >= 0)
                {
                    int msgStart = startIdx + alertPrefix.Length;
                    int endIdx = script.IndexOf("')", msgStart, StringComparison.Ordinal);
                    if (endIdx > msgStart)
                    {
                        string newMessage = "Modified alert message";
                        // Rebuild the script with the new alert text
                        script = script.Substring(0, msgStart) + newMessage + script.Substring(endIdx);
                    }
                }

                // Update the script back into the document (replace existing entry)
                doc.JavaScript["InitScript"] = script;
            }

            // Save the modified PDF (PDF format, no special SaveOptions needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}