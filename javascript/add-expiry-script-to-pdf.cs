// Add Expiry JavaScript to PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, embedding a JavaScript action that closes the
// document after a specified expiry date, and saving the modified file.
//
// Aspose.PDF for .NET 26.11.0 example (Javascript), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // JavascriptAction lives here

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_expiry.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // JavaScript that closes the document after the specified expiry date/time
            // PDF JavaScript uses var, not C# syntax.
            string expiryScript = @"var now = new Date();
var expiry = new Date('2025-12-31T23:59:59');
if (now > expiry) {
    this.closeDoc();
}";

            // Assign the script to the document's OpenAction so it runs when the PDF is opened
            doc.OpenAction = new JavascriptAction(expiryScript);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with expiry script saved to '{outputPath}'.");
    }
}
