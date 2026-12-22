// Update Annotation Author and Title on PDF Page
//
// Loads a PDF, accesses the second annotation on page 2, sets its author (Subject) and title, and
// saves the updated document.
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
        Document doc = new Document(inputPath);

        // Pages are 1‑based. Get page 2.
        Page page = doc.Pages[2];
        if (page == null)
        {
            Console.Error.WriteLine("Page 2 does not exist.");
            return;
        }

        // Ensure there is an annotation at index 1 (second annotation).
        if (page.Annotations == null || page.Annotations.Count <= 1)
        {
            Console.Error.WriteLine("Annotation at index 1 on page 2 not found.");
        }
        else
        {
            // Retrieve the annotation.
            Annotation ann = page.Annotations[1];

            // The author information is stored in the Subject property of markup annotations.
            if (ann is MarkupAnnotation markup)
            {
                markup.Subject = "Dave";   // set author equivalent
                markup.Title   = "Review"; // set title
            }
            else
            {
                Console.Error.WriteLine("The annotation is not a markup annotation; author and title cannot be set.");
            }
        }

        // Save the modified PDF.
        doc.Save(outputPath);
        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
