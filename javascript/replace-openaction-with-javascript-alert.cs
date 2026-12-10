// Replace PDF OpenAction with JavaScript Alert
//
// The example loads a PDF, removes any existing OpenAction that contains JavaScript, adds a new
// JavaScript OpenAction that displays a welcome alert, and saves the modified document.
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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Remove any existing OpenAction that is a JavaScript action
            if (doc.OpenAction is JavascriptAction)
            {
                doc.OpenAction = null;
            }

            // Create a new JavaScript action that shows a welcome alert
            doc.OpenAction = new JavascriptAction("app.alert('Welcome to the PDF!');");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
