// Set PDF Viewer Preferences (Center Window & Hide Menubar)
//
// Shows how to load a PDF with Aspose.Pdf, enable the CenterWindow and HideMenubar viewer
// preferences, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "viewCustom.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF using the core Document API
            Document doc = new Document(inputPath);

            // Set viewer preferences directly on the Document object
            doc.CenterWindow = true;   // Center the window when the PDF is opened
            doc.HideMenubar = true;    // Hide the menu bar when the PDF is opened

            // Save the modified PDF
            doc.Save(outputPath);

            Console.WriteLine($"Viewer preferences applied and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
