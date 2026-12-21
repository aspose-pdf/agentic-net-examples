// Center PDF Viewer Window
//
// Loads an existing PDF, enables the CenterWindow option so the viewer opens with a centered
// window, and saves the modified file.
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
        const string outputPath = "CenteredWindow.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, enable CenterWindow, and save the result
        using (Document doc = new Document(inputPath))
        {
            doc.CenterWindow = true;          // Show the PDF viewer with the window centered
            doc.Save(outputPath);             // Save the modified document
        }

        Console.WriteLine($"PDF saved with CenterWindow=true to '{outputPath}'.");
    }
}