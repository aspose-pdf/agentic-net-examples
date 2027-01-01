// Add JavaScript Open Action to PDF
//
// Shows how to load a PDF with Aspose.Pdf, attach a JavaScript action that runs when the document
// is opened, and save the updated file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades javascript), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string resultPath = "result.pdf";
        const string javaScript = "app.alert('Hello from JavaScript!');";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the PDF document.
        Document doc = new Document(sourcePath);

        // Add JavaScript that runs when the document is opened.
        doc.OpenAction = new JavascriptAction(javaScript);

        // Save the modified PDF.
        doc.Save(resultPath);

        Console.WriteLine($"JavaScript added and saved to '{resultPath}'.");
    }
}