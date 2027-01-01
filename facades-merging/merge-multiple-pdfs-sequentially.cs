// Append Multiple PDFs into a Single Document
//
// Demonstrates how to merge three PDF files sequentially by loading the first as a base document
// and appending the remaining PDFs using Aspose.Pdf's page insertion API.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdf1 = "first.pdf";
        const string pdf2 = "second.pdf";
        const string pdf3 = "third.pdf";
        const string outputPdf = "merged.pdf";

        // Verify that all source files exist
        if (!File.Exists(pdf1) || !File.Exists(pdf2) || !File.Exists(pdf3))
        {
            Console.Error.WriteLine("One or more input PDF files were not found.");
            return;
        }

        try
        {
            // Load the first PDF as the base document.
            Document merged = new Document(pdf1);

            // Append the remaining PDFs.
            AppendPdf(merged, pdf2);
            AppendPdf(merged, pdf3);

            // Save the merged result.
            merged.Save(outputPdf);
            Console.WriteLine($"Successfully merged PDFs into '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF merge: {ex.Message}");
        }
    }

    /// <summary>
    /// Appends all pages of the source PDF to the destination document.
    /// </summary>
    /// <param name="destination">The document that will receive the pages.</param>
    /// <param name="sourcePath">Path to the PDF whose pages should be appended.</param>
    private static void AppendPdf(Document destination, string sourcePath)
    {
        // Load the source document.
        Document src = new Document(sourcePath);
        // Insert the source pages at the end of the destination document.
        destination.Pages.Insert(destination.Pages.Count + 1, src.Pages);
    }
}
