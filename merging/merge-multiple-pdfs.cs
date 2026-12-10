// Merge Multiple PDFs into a Single Document
//
// Shows how to load three PDF files, append their pages to a target document using Aspose.Pdf, and
// save the combined PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths to the source PDF files
        const string pdf1 = "file1.pdf";
        const string pdf2 = "file2.pdf";
        const string pdf3 = "file3.pdf";
        const string output = "merged.pdf";

        // Verify that all input files exist
        if (!File.Exists(pdf1) || !File.Exists(pdf2) || !File.Exists(pdf3))
        {
            Console.Error.WriteLine("One or more input PDF files were not found.");
            return;
        }

        // Merge the three PDFs. The target document (pdf1) remains alive until Save() completes.
        using (Document target = new Document(pdf1))
        using (Document source2 = new Document(pdf2))
        using (Document source3 = new Document(pdf3))
        {
            // Append pages from the second and third PDFs to the target document
            target.Pages.Add(source2.Pages);
            target.Pages.Add(source3.Pages);

            // Save the merged document
            target.Save(output);
        }

        Console.WriteLine($"Merged PDF saved to '{output}'.");
    }
}