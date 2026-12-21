// Convert PDF to LaTeX with Image Extraction
//
// Demonstrates loading a PDF, configuring LaTeXSaveOptions to store extracted images in a specified
// folder, and saving the document as a LaTeX (.tex) file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.tex";
        const string outDir     = "tempImages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the directory for extracted images exists
                Directory.CreateDirectory(outDir);

                // LaTeXSaveOptions is the correct SaveOptions subclass for LaTeX output
                LaTeXSaveOptions latexOpts = new LaTeXSaveOptions
                {
                    OutDirectoryPath = outDir
                };

                // Save as LaTeX; passing the options ensures non‑PDF format is respected
                doc.Save(outputPath, latexOpts);
            }

            Console.WriteLine($"PDF successfully saved as LaTeX to '{outputPath}'. Images stored in '{outDir}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}