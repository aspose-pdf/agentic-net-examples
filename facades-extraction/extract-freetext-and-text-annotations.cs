// Extract FreeText and Text Annotations to a New PDF
//
// Demonstrates how to filter FreeText and Text annotations from a source PDF and copy them into a
// new PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "extracted_annotations.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the source document.
        var srcDoc = new Document(inputPdf);

        // Create a new document that will contain only the selected annotations.
        var outDoc = new Document();
        // Ensure at least one page exists – Aspose.Pdf requires a page before adding annotations.
        outDoc.Pages.Add();

        // Define the annotation types we are interested in.
        AnnotationType[] wantedTypes = new[] { AnnotationType.FreeText, AnnotationType.Text };

        // Iterate through all pages of the source document.
        for (int pageIdx = 1; pageIdx <= srcDoc.Pages.Count; pageIdx++)
        {
            var srcPage = srcDoc.Pages[pageIdx];

            // Add missing pages to the output document so the page numbers match.
            while (outDoc.Pages.Count < pageIdx)
                outDoc.Pages.Add();

            foreach (Annotation ann in srcPage.Annotations)
            {
                // Keep only the desired annotation types.
                if (Array.IndexOf(wantedTypes, ann.AnnotationType) < 0)
                    continue;

                // Clone the annotation because an annotation instance belongs to a single document.
                Annotation cloned = (Annotation)ann.Clone();
                outDoc.Pages[pageIdx].Annotations.Add(cloned);
            }
        }

        outDoc.Save(outputPdf);
        Console.WriteLine($"Annotations of type FreeText and Text saved to '{outputPdf}'.");
    }
}
