// Update PDF Annotation Author and Title
//
// The example loads a PDF, accesses a specific markup annotation on page 6, changes its author (via
// Subject) and title, and saves the modified document.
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

        try
        {
            // Load the PDF document
            Document doc = new Document(inputPath);

            // Page numbers are 1‑based; annotation indexes are zero‑based
            int pageNumber = 6;
            int annotationIndex = 1;

            // Ensure the requested page exists
            if (doc.Pages.Count < pageNumber)
            {
                Console.Error.WriteLine($"Page {pageNumber} does not exist in the document.");
                return;
            }

            Page page = doc.Pages[pageNumber];

            // Ensure the annotation index is valid for the page
            if (page.Annotations == null || page.Annotations.Count <= annotationIndex)
            {
                Console.Error.WriteLine($"Annotation index {annotationIndex} does not exist on page {pageNumber}.");
                return;
            }

            // Retrieve the target annotation
            Annotation annotation = page.Annotations[annotationIndex];

            // Title is defined only on markup annotations, so cast accordingly
            if (annotation is MarkupAnnotation markup)
            {
                // Use Subject to store the author information (Author property does not exist)
                markup.Subject = "Bob";
                markup.Title = "Draft";
            }
            else
            {
                Console.Error.WriteLine("The selected annotation does not support Title/Author properties.");
                return;
            }

            // Save the modified PDF
            doc.Save(outputPath);

            Console.WriteLine($"Annotation updated and PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
