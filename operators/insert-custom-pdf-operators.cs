// Insert Custom PDF Operators into a Page
//
// Demonstrates how to access a page's content stream, insert low‑level PDF graphics operators (q,
// rg, re, f, Q) using Aspose.Pdf.Operators, and save the updated PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // Low‑level PDF operators

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_custom.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based
            Page page = doc.Pages[1];

            // Insert custom operators at the beginning of the page's content stream.
            // OperatorCollection (page.Contents) is also 1‑based, so we insert in reverse order.
            page.Contents.Insert(1, new GRestore());                     // Q – restore graphics state
            page.Contents.Insert(1, new Fill());                         // f – fill the rectangle
            page.Contents.Insert(1, new Re(100, 100, 200, 50));          // re – rectangle definition
            page.Contents.Insert(1, new SetRGBColor(1, 0, 0));           // rg – set fill color to red (1 0 0)
            page.Contents.Insert(1, new GSave());                       // q – save graphics state

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom operators to '{outputPath}'.");
    }
}
