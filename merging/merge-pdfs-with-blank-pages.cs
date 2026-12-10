// Merge PDFs and Insert Blank Pages
//
// Demonstrates how to merge three PDF files into a single document using Aspose.Pdf, inserting a
// blank page after each original PDF before saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdf1 = "file1.pdf";
        const string pdf2 = "file2.pdf";
        const string pdf3 = "file3.pdf";
        const string output = "merged_with_blanks.pdf";

        // Ensure input files exist
        if (!File.Exists(pdf1) || !File.Exists(pdf2) || !File.Exists(pdf3))
        {
            Console.Error.WriteLine("One or more input PDF files are missing.");
            return;
        }

        // Merge PDFs and insert a blank page after each original document
        using (Document target = new Document(pdf1))
        using (Document source2 = new Document(pdf2))
        using (Document source3 = new Document(pdf3))
        {
            // Blank page after the first document (already loaded in target)
            target.Pages.Add();

            // Append pages from the second document
            target.Pages.Add(source2.Pages);

            // Blank page after the second document
            target.Pages.Add();

            // Append pages from the third document
            target.Pages.Add(source3.Pages);

            // Blank page after the third document
            target.Pages.Add();

            // Save the merged PDF with inserted blank pages
            target.Save(output);
        }

        Console.WriteLine($"Merged PDF saved to '{output}'.");
    }
}