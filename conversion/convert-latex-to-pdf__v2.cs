// Convert LaTeX to PDF using Aspose.Pdf
//
// Shows how to load a .tex file with LatexLoadOptions and save it as a PDF document using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string latexPath = "input.tex";
        const string pdfPath   = "output.pdf";

        if (!File.Exists(latexPath))
        {
            Console.Error.WriteLine($"LaTeX file not found: {latexPath}");
            return;
        }

        // Load the LaTeX file with LatexLoadOptions
        LatexLoadOptions loadOptions = new LatexLoadOptions();

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(latexPath, loadOptions))
        {
            // Save the document as PDF (default format)
            doc.Save(pdfPath);
        }

        Console.WriteLine($"LaTeX converted to PDF: '{pdfPath}'");
    }
}