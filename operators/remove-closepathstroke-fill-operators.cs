// Remove ClosePathStroke and Fill Operators from PDF Pages
//
// Shows how to load a PDF, iterate through each page's content stream, delete the ClosePathStroke
// and Fill drawing operators, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF using the core Document API (no Facades)
        Document doc = new Document(inputPath);

        // Iterate through all pages (pages are 1‑based in the Document API)
        foreach (Page page in doc.Pages)
        {
            // The page's content stream is an OperatorCollection accessed via page.Contents
            OperatorCollection ops = page.Contents;

            // Iterate backwards because the collection is 1‑based and we will delete items
            for (int i = ops.Count; i >= 1; i--)
            {
                Operator op = ops[i];
                if (op is ClosePathStroke || op is Fill)
                {
                    // Remove the operator; OperatorCollection uses Delete (1‑based index)
                    ops.Delete(i);
                }
            }
        }

        // Save the modified PDF
        doc.Save(outputPath);
        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
