// Merge Multiple PDFs Sequentially
//
// Shows how to combine three PDF files into a single document by copying the first file and
// appending the others using Aspose.Pdf's Document and Pages.Insert methods.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Document for page manipulation

class Program
{
    static void Main()
    {
        // Input PDF files – ensure they exist before proceeding
        const string pdf1 = "first.pdf";
        const string pdf2 = "second.pdf";
        const string pdf3 = "third.pdf";

        // Output file that will contain all pages sequentially
        const string outputPdf = "merged.pdf";

        // Validate input files
        if (!File.Exists(pdf1) || !File.Exists(pdf2) || !File.Exists(pdf3))
        {
            Console.Error.WriteLine("One or more source PDF files are missing.");
            return;
        }

        // Initialise the output file with the first PDF (copy it so the file exists).
        File.Copy(pdf1, outputPdf, true);

        // Append the remaining PDFs using Document.Pages.Insert (recommended over PdfFileEditor.Append).
        AppendAllPages(pdf2, outputPdf);
        AppendAllPages(pdf3, outputPdf);

        Console.WriteLine($"Successfully merged PDFs into '{outputPdf}'.");
    }

    /// <summary>
    /// Appends every page of <paramref name="sourcePdf"/> to <paramref name="destPdf"/>.
    /// Uses Document.Pages.Insert which works with all recent Aspose.PDF versions.
    /// </summary>
    private static void AppendAllPages(string sourcePdf, string destPdf)
    {
        // Load the destination (already contains previous pages) and the source document.
        var destDoc = new Document(destPdf);
        var srcDoc = new Document(sourcePdf);

        // Insert the source pages at the end of the destination document.
        // target.Pages.Count is 1‑based, so we insert after the last page.
        destDoc.Pages.Insert(destDoc.Pages.Count + 1, srcDoc.Pages);

        // Save back to the same file.
        destDoc.Save(destPdf);
    }
}
