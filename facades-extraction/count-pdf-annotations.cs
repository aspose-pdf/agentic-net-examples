// Count PDF Annotations and Write to Text File
//
// Loads a PDF, iterates through its pages to count all annotations, and writes the total count to a
// text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "AnnotationCount.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document using Aspose.Pdf.Document (PdfExtractor does not expose annotation extraction)
        Document pdfDoc = new Document(inputPdf);

        // Count all annotations present in the document
        int count = 0;
        foreach (Page page in pdfDoc.Pages)
        {
            // The Annotations collection may be null for pages without annotations
            count += page.Annotations?.Count ?? 0;
        }

        // Write the count to a text file
        File.WriteAllText(outputTxt, count.ToString());

        Console.WriteLine($"Total annotations extracted: {count}");
        Console.WriteLine($"Count written to '{outputTxt}'.");
    }
}
