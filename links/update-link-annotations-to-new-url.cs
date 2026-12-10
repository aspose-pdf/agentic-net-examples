// Update Link Annotations to New URL in PDF
//
// Shows how to iterate through a PDF's link annotations, replace each annotation's action with a
// GoToURIAction that points to a new web address, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "updated.pdf";
        const string newUrl     = "https://www.example.com/new-page";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate through all pages and their annotations
            foreach (Page page in doc.Pages)
            {
                foreach (Annotation annot in page.Annotations)
                {
                    // Look for a LinkAnnotation (the type used for hyperlink annotations)
                    if (annot is LinkAnnotation linkAnnot)
                    {
                        // Replace the existing action with a new GoToURIAction pointing to the new URL
                        linkAnnot.Action = new GoToURIAction(newUrl);
                        // If you only want to update the first link, uncomment the next line
                        // return;
                    }
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Link annotations updated and saved to '{outputPath}'.");
    }
}