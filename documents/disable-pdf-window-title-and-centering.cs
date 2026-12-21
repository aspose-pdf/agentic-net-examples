// Disable CenterWindow and DisplayDocTitle in PDF
//
// Loads a PDF, turns off the CenterWindow and DisplayDocTitle properties, and saves the modified
// document as a new file without a window title.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "NoWindowTitle.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Disable centering the window when the PDF is opened
            doc.CenterWindow = false;

            // Do not display the document title in the window title bar
            doc.DisplayDocTitle = false;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF without window title to '{outputPath}'.");
    }
}