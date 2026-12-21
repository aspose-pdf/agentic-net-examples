// Convert PostScript to PDF with Custom Font Folders
//
// Demonstrates loading a PostScript file using PsLoadOptions with specified font directories,
// converting it to a PDF document, and saving the result.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Load option classes (e.g., PsLoadOptions) are in this namespace

class Program
{
    static void Main()
    {
        const string inputPsPath = "input.ps";
        const string outputPdfPath = "output.pdf";

        // Verify the source PostScript file exists
        if (!File.Exists(inputPsPath))
        {
            Console.Error.WriteLine($"File not found: {inputPsPath}");
            return;
        }

        // Configure loading options for PostScript, including custom font folders
        var psLoadOptions = new PsLoadOptions
        {
            // Add one or more directories that contain the fonts required by the PS file
            FontsFolders = new[] { @"C:\MyFonts", @"D:\SharedFonts" }
        };

        // Load the PostScript file into a Document using the configured options
        using (var pdfDoc = new Document(inputPsPath, psLoadOptions))
        {
            // Save the resulting PDF; default format is PDF
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PostScript converted and saved as PDF: {outputPdfPath}");
    }
}
