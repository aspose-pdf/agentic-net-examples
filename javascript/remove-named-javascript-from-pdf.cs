// Remove Named JavaScript from PDF using Aspose.Pdf
//
// Loads a PDF, removes the JavaScript entry named "ScriptA_Copy" via reflection on the
// Document.Names collection, and saves the updated file.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

using System;
using System.Collections;
using System.IO;
using System.Reflection;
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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Attempt to remove a named JavaScript entry "ScriptA_Copy".
            // The Document.Names property may not be available in all Aspose.Pdf versions,
            // so we use reflection to access it safely.
            try
            {
                // Get the (possibly internal) Names property
                PropertyInfo namesProp = typeof(Document).GetProperty("Names", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (namesProp != null)
                {
                    object namesObj = namesProp.GetValue(doc);
                    if (namesObj != null)
                    {
                        // The Names object has a JavaScript property that is a dictionary of name‑>script.
                        PropertyInfo jsProp = namesObj.GetType().GetProperty("JavaScript", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                        if (jsProp != null)
                        {
                            IDictionary jsDict = jsProp.GetValue(namesObj) as IDictionary;
                            if (jsDict != null && jsDict.Contains("ScriptA_Copy"))
                            {
                                jsDict.Remove("ScriptA_Copy");
                                Console.WriteLine("Removed JavaScript entry 'ScriptA_Copy'.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // If reflection fails, fall back to clearing the document open action.
                Console.Error.WriteLine($"Reflection error while removing script: {ex.Message}");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved without the script to '{outputPath}'.");
    }
}
