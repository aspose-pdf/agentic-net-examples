// Add Custom Menu Item to PDF via JavaScript
//
// Demonstrates loading a PDF with Aspose.Pdf, injecting a JavaScript OpenAction that registers a
// custom Tools menu item, and saving the modified document.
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
            // JavaScript that registers a custom menu item under the Tools menu
            string script = "app.addMenuItem({cName:'MyCustomItem',cUser:'My Custom Item',cParent:'Tools',cExec:'app.alert(\"Custom menu clicked!\");'});";

            // Assign the script to the document's OpenAction (JavaScriptCollection does not support Add)
            doc.OpenAction = new JavascriptAction(script);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom script to '{outputPath}'.");
    }
}
