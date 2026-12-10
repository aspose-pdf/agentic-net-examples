// Add OpenAction JavaScript to Set PDF Title
//
// Shows how to load a PDF with Aspose.Pdf, attach a JavaScript action that changes the document
// title via the OpenAction, and save the updated file.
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

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // JavaScript that changes the document title when the PDF is opened
            JavascriptAction openJs = new JavascriptAction("app.title = \"Accessible PDF\";");

            // Assign the JavaScript action to the document's OpenAction
            doc.OpenAction = openJs;

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with OpenAction JavaScript to '{outputPath}'.");
    }
}