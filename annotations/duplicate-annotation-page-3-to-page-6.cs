// Duplicate PDF Annotation by Index to Another Page
//
// Loads a PDF, retrieves an annotation from a specified page by its zero‑based index, creates a
// copy on a different page, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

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
        const int sourcePageNumber = 3;   // page to read annotation from (1‑based)
        const int targetPageNumber = 6;   // page to duplicate annotation onto (1‑based)
        const int annotationIndex   = 0;  // zero‑based index within the source page's Annotations collection

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Validate page numbers
                if (doc.Pages.Count < Math.Max(sourcePageNumber, targetPageNumber))
                {
                    Console.Error.WriteLine("Document does not contain the required pages.");
                    return;
                }

                Page sourcePage = doc.Pages[sourcePageNumber];
                Page targetPage = doc.Pages[targetPageNumber];

                // Ensure the source page has enough annotations
                if (sourcePage.Annotations.Count <= annotationIndex)
                {
                    Console.Error.WriteLine($"Annotation index {annotationIndex} out of range on page {sourcePageNumber}.");
                    return;
                }

                // Retrieve the annotation from the source page
                Annotation srcAnnotation = sourcePage.Annotations[annotationIndex];

                // Duplicate based on the concrete annotation type.
                // Here we handle TextAnnotation explicitly; other types can be added similarly.
                if (srcAnnotation is TextAnnotation textAnno)
                {
                    // Create a new TextAnnotation on the target page with the same rectangle
                    TextAnnotation dup = new TextAnnotation(targetPage, new Rectangle(
                        textAnno.Rect.LLX, textAnno.Rect.LLY,
                        textAnno.Rect.URX, textAnno.Rect.URY));

                    // Copy common properties
                    dup.Title    = textAnno.Title;
                    dup.Contents = textAnno.Contents;
                    dup.Open     = textAnno.Open;
                    dup.Icon     = textAnno.Icon;
                    dup.Color    = textAnno.Color;
                    dup.Border   = textAnno.Border;

                    // Add the duplicated annotation to the target page
                    targetPage.Annotations.Add(dup);
                }
                else
                {
                    // For other annotation types, create a generic copy using the base class constructor
                    // Most annotation types have a constructor (Page, Rectangle). We reuse the rectangle.
                    Annotation dup = (Annotation)Activator.CreateInstance(
                        srcAnnotation.GetType(),
                        targetPage,
                        new Rectangle(
                            srcAnnotation.Rect.LLX, srcAnnotation.Rect.LLY,
                            srcAnnotation.Rect.URX, srcAnnotation.Rect.URY));

                    // Copy properties that exist on the base Annotation class
                    dup.Color  = srcAnnotation.Color;
                    dup.Border = srcAnnotation.Border;

                    // Add the duplicated annotation
                    targetPage.Annotations.Add(dup);
                }

                // Save the modified PDF
                doc.Save(outputPath);
                Console.WriteLine($"Annotation duplicated and saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}