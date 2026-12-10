// Embed Expiry JavaScript in PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, adding a JavaScript action that closes the document
// after a specified expiry date, and saving the modified file.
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
        const string outputPath = "output_expiry.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // JavaScript expiry script.
            // JavaScript months are zero‑based, so December is month 11.
            // The script closes the document if the current date is past the expiry date.
            string expiryScript = @"\
                var expiry = new Date(2025, 11, 31); // 31 Dec 2025 (month 11 = zero‑based)\n" +
                "if (new Date() > expiry) { this.closeDoc(); }";

            // Assign the script to the document's OpenAction (executed when the PDF is opened)
            doc.OpenAction = new JavascriptAction(expiryScript);

            // Save the modified PDF (PDF format, no SaveOptions needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with expiry script saved to '{outputPath}'.");
    }
}
