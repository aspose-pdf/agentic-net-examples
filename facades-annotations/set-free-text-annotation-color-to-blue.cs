// Change Free Text Annotation Color to Blue
//
// Shows how to find a Free Text annotation in a PDF with Aspose.Pdf, set its color to blue, and
// save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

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

        // Load the PDF document.
        Document pdfDocument = new Document(inputPath);

        bool annotationFound = false;

        // Iterate through all pages and their annotations.
        foreach (Page page in pdfDocument.Pages)
        {
            foreach (Annotation annot in page.Annotations)
            {
                if (annot is FreeTextAnnotation freeText)
                {
                    // Change the annotation color to blue.
                    freeText.Color = Color.Blue;
                    annotationFound = true;
                    // If you only need to modify the first Free Text annotation, break out.
                    break;
                }
            }
            if (annotationFound) break;
        }

        if (!annotationFound)
        {
            Console.WriteLine("No Free Text annotation found.");
        }
        else
        {
            Console.WriteLine("Free Text annotation color changed to blue.");
        }

        // Save the modified PDF.
        pdfDocument.Save(outputPath);
        Console.WriteLine($"Saved to '{outputPath}'.");
    }
}
