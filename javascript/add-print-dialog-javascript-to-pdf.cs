// Add Print Dialog JavaScript to PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, assigning a document‑level JavaScript action that
// opens the print dialog when the file is opened, and saving the modified PDF.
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

        using (Document doc = new Document(inputPath))
        {
            // Assign a document‑level JavaScript action that opens the print dialog when the PDF is opened
            doc.OpenAction = new JavascriptAction("this.print(true);");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with JavaScript to '{outputPath}'.");
    }
}
