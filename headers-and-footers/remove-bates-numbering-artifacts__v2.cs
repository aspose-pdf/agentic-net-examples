// Remove Bates Numbering Artifacts from PDF Pages
//
// Demonstrates loading a PDF with Aspose.Pdf, iterating through each page, identifying artifacts
// whose CustomSubtype is "BatesN", removing them, and saving the cleaned document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Collect artifacts with CustomSubtype "BatesN"
                var toRemove = new List<Artifact>();
                foreach (Artifact art in page.Artifacts)
                {
                    if (art.CustomSubtype == "BatesN")
                        toRemove.Add(art);
                }

                // Remove the collected artifacts from the page
                foreach (Artifact art in toRemove)
                {
                    // Use the Delete method – the Remove extension targets IDictionary and causes a compile error
                    page.Artifacts.Delete(art);
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bates numbering artifacts removed. Saved to '{outputPath}'.");
    }
}
