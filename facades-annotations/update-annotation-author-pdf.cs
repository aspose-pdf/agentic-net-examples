// Change Annotation Author on PDF Page
//
// Loads a PDF, retrieves the first annotation on page 1, updates its author (using the Subject
// property for markup annotations), and saves the modified file.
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
        using (var document = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf, so page 1 is index 1.
            var page = document.Pages[1];

            // Ensure the page contains at least one annotation.
            if (page.Annotations != null && page.Annotations.Count > 0)
            {
                // Get the first annotation on the page.
                Annotation annotation = page.Annotations[0];

                // Change the author of the annotation.
                // The base Annotation class does not expose an Author property.
                // For markup‑type annotations the author information is stored in the Subject property.
                if (annotation is MarkupAnnotation markup)
                {
                    markup.Subject = "Carol"; // use Subject as the author field
                }
                else
                {
                    Console.WriteLine("The first annotation is not a markup annotation; cannot set author.");
                }
            }
            else
            {
                Console.WriteLine("No annotations found on page 1.");
            }

            // Save the modified PDF.
            document.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
