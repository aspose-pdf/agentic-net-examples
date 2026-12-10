// Update Link Annotation to Remote PDF
//
// Loads a PDF, finds the first LinkAnnotation, replaces its action with a GoToRemoteAction that
// opens a different PDF, and saves the result.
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
        const string inputPdfPath   = "source.pdf";      // PDF to modify
        const string targetPdfPath  = "target.pdf";      // PDF referenced by the new action
        const string outputPdfPath  = "updated.pdf";     // Resulting PDF

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            bool linkFound = false;

            // Pages are 1‑based in Aspose.Pdf
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];

                // Iterate over all annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // We are interested only in LinkAnnotation objects
                    if (annotation is LinkAnnotation link)
                    {
                        // OPTIONAL: add your own filter here (e.g., by rectangle or title)
                        // if (link.Title != "MyLink") continue;

                        // Replace the existing action with a GoToRemoteAction that points to another PDF.
                        // Use the overload that takes the file path and the target page number (1‑based).
                        // The NewWindow property is of type ExtendedBoolean; assign the enum value.
                        link.Action = new GoToRemoteAction(
                            targetPdfPath,
                            1 // target page number in the remote PDF
                        )
                        {
                            NewWindow = Aspose.Pdf.ExtendedBoolean.True
                        };

                        linkFound = true;
                        break; // exit inner foreach
                    }
                }

                if (linkFound) break; // exit outer for‑loop once the link is updated
            }

            if (!linkFound)
                Console.WriteLine("No LinkAnnotation was found in the document.");

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved to '{outputPdfPath}'.");
    }
}
