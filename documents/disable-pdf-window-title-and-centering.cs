// Disable PDF Window Title and Centering
//
// Shows how to load a PDF with Aspose.Pdf, turn off the CenterWindow and DisplayDocTitle options,
// and save the result as a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Documents), compile-tested before publishing.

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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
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