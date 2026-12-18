// Generate Markdown Diff of PDFs Excluding Tables
//
// Loads two PDF files, compares their text as flat documents while ignoring tables, and saves the
// differences as a Markdown file.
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
        const string pdfPath1 = "first.pdf";
        const string pdfPath2 = "second.pdf";
        const string outputMd = "diff.md";

        if (!File.Exists(pdfPath1) || !File.Exists(pdfPath2))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        using (Document doc1 = new Document(pdfPath1))
        using (Document doc2 = new Document(pdfPath2))
        {
            // Compare the two PDFs as flat documents, excluding tables.
            List<DiffOperation> diffs = TextPdfComparer.CompareFlatDocuments(
                doc1,
                doc2,
                new ComparisonOptions { ExcludeTables = true });

            // Generate Markdown diff and save it.
            new MarkdownDiffOutputGenerator().GenerateOutput(diffs, outputMd);
        }

        Console.WriteLine($"Markdown diff saved to '{outputMd}'.");
    }
}