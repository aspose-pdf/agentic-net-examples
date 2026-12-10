// Concatenate PDFs with Unique Form Field Names
//
// Demonstrates merging two PDF files while ensuring form fields remain unique by setting
// KeepFieldsUnique and defining a UniqueSuffix.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdf1 = "first.pdf";
        const string pdf2 = "second.pdf";
        const string output = "merged.pdf";

        if (!File.Exists(pdf1))
        {
            Console.Error.WriteLine($"File not found: {pdf1}");
            return;
        }
        if (!File.Exists(pdf2))
        {
            Console.Error.WriteLine($"File not found: {pdf2}");
            return;
        }

        // PdfFileEditor does not implement IDisposable, so we instantiate it directly.
        PdfFileEditor editor = new PdfFileEditor();

        // Keep form fields unique when concatenating and define the suffix pattern.
        editor.KeepFieldsUnique = true;
        editor.UniqueSuffix = "_%NUM%";

        // Concatenate the two PDFs and save the result.
        editor.Concatenate(pdf1, pdf2, output);

        Console.WriteLine($"PDFs concatenated and saved to '{output}'.");
    }
}