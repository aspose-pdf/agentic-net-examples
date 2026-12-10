// Add Alpha, Beta, Gamma Pages to PDF
//
// Demonstrates how to open an existing PDF, add three new pages, insert specific text on each page,
// and save the updated document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "Sample40.pdf";
        const string outputPath = "SampleAlphaBetaGamma.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF; the using block ensures deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Add three new pages at the end of the document.
            // Pages.Add() returns the newly created Page object.
            Page pageAlpha = doc.Pages.Add();
            Page pageBeta  = doc.Pages.Add();
            Page pageGamma = doc.Pages.Add();

            // Insert the required text on each new page.
            TextFragment tfAlpha = new TextFragment("Alpha");
            pageAlpha.Paragraphs.Add(tfAlpha);

            TextFragment tfBeta = new TextFragment("Beta");
            pageBeta.Paragraphs.Add(tfBeta);

            TextFragment tfGamma = new TextFragment("Gamma");
            pageGamma.Paragraphs.Add(tfGamma);

            // Save the updated PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved new PDF as '{outputPath}'.");
    }
}