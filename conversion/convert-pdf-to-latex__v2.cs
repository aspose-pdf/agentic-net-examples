// Convert PDF to LaTeX with Aspose.Pdf
//
// Demonstrates opening a PDF file and saving it as a LaTeX (.tex) document using Aspose.Pdf's
// default LaTeXSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.tex";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Save the document as LaTeX using the default LaTeXSaveOptions
                LaTeXSaveOptions latexOptions = new LaTeXSaveOptions();
                doc.Save(outputPath, latexOptions);
            }

            Console.WriteLine($"PDF successfully saved as LaTeX to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}