// Set Line Annotation Thickness to 3 Points
//
// Loads a PDF, locates a line annotation on a specific page, changes its border width to 3 points,
// and saves the updated document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document pdf = new Document(inputPath);

        // 1‑based page number, zero‑based annotation index on that page
        int pageNumber      = 1; // first page
        int annotationIndex = 0; // first annotation on the page

        // Retrieve the page
        Page page = pdf.Pages[pageNumber];
        if (page == null)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist.");
            return;
        }

        // Ensure the annotation index is valid
        if (annotationIndex < 0 || annotationIndex >= page.Annotations.Count)
        {
            Console.Error.WriteLine($"Annotation index {annotationIndex} is out of range on page {pageNumber}.");
            return;
        }

        // Get the annotation and, if it is a line annotation, set its thickness (border width) to 3 points
        Annotation annot = page.Annotations[annotationIndex];
        if (annot is LineAnnotation lineAnnot)
        {
            // The line thickness is controlled by the Border.Width property (int, points)
            // If a Border object already exists, just set its Width; otherwise create a new one.
            if (lineAnnot.Border != null)
            {
                lineAnnot.Border.Width = 3;
            }
            else
            {
                lineAnnot.Border = new Border(lineAnnot) { Width = 3 };
            }
        }
        else
        {
            Console.Error.WriteLine("The specified annotation is not a LineAnnotation.");
            return;
        }

        // Save the modified PDF
        pdf.Save(outputPath);

        Console.WriteLine($"Line annotation thickness updated and saved to '{outputPath}'.");
    }
}
