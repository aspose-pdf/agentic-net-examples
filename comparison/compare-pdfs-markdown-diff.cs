// Generate Markdown Diff for PDFs Using Flat Text Comparison
//
// Loads two PDF files, performs a flat‑text comparison page by page with Aspose.Pdf.Comparison, and
// writes the differences to a Markdown file.
//
// Aspose.PDF for .NET 26.12.0 example (Comparison), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Comparison;

class Program
{
    static void Main()
    {
        const string firstPdfPath = "first.pdf";
        const string secondPdfPath = "second.pdf";
        const string markdownPath = "diff.md";

        if (!File.Exists(firstPdfPath) || !File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // Load the PDF documents
        var firstDoc = new Document(firstPdfPath);
        var secondDoc = new Document(secondPdfPath);

        // Comparison options – defaults are sufficient for flat‑text comparison
        var compareOptions = new ComparisonOptions();

        // Perform flat‑text comparison; returns a list of diff operations per page
        List<List<DiffOperation>> pageDiffs = TextPdfComparer.CompareDocumentsPageByPage(
            firstDoc, secondDoc, compareOptions);

        // Generate Markdown diff file
        var markdownGenerator = new MarkdownDiffOutputGenerator();
        markdownGenerator.GenerateOutput(pageDiffs, markdownPath);

        Console.WriteLine($"Markdown diff saved to '{markdownPath}'.");
    }
}
