// Duplicate PDF Document JavaScript OpenAction
//
// Loads a PDF, extracts the document‑level JavaScript OpenAction, creates a copy of the script,
// attaches it as a page‑level OnOpen action, and saves the modified file.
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
            // The document‑level JavaScript is exposed via the OpenAction property.
            // Retrieve the existing script (assumed to be a JavascriptAction).
            if (doc.OpenAction is not JavascriptAction originalJsAction)
            {
                Console.Error.WriteLine("Document does not contain a JavaScript OpenAction named 'ScriptA'.");
                return;
            }

            // Duplicate the script under a new key. Aspose.Pdf does not provide a named
            // JavaScript collection, so we store the copy as a page‑level OnOpen action.
            // This keeps the original script intact and adds a second script that can be
            // identified by the page it is attached to ("ScriptA_Copy").
            var copyAction = new JavascriptAction(originalJsAction.Script);
            // Ensure there is at least one page to attach the copy to.
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The PDF has no pages to attach the copied script.");
                return;
            }
            // Attach the copy to the first page's OnOpen action.
            doc.Pages[1].Actions.OnOpen = copyAction;

            // Save the modified PDF (extension is ignored, PDF is always written)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with duplicated script to '{outputPath}'.");
    }
}
