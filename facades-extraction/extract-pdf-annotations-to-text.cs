// Extract PDF Annotation Contents to Text File
//
// Shows how to iterate through a PDF document's pages and annotations with Aspose.Pdf, collect each
// annotation's Contents property, and write the results to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "AnnotationsList.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document using the Document class (PdfExtractor does not expose annotations).
        Document doc = new Document(inputPdf);

        var contents = new List<string>();

        // Pages and Annotations collections are 1‑based in Aspose.Pdf.
        for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
        {
            var page = doc.Pages[pageNum];
            for (int annIdx = 1; annIdx <= page.Annotations.Count; annIdx++)
            {
                var annotation = page.Annotations[annIdx];
                // Some annotation types may have a null Contents property.
                contents.Add(annotation.Contents ?? string.Empty);
            }
        }

        // Write each annotation's content on a separate line.
        File.WriteAllLines(outputTxt, contents);

        Console.WriteLine($"Annotation contents saved to '{outputTxt}'.");
    }
}
