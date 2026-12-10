// Update Link Annotation to Remote PDF with GoToRemoteAction
//
// Loads a PDF, finds the first link annotation, replaces its action with a GoToRemoteAction that
// points to another PDF file, and saves the updated document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "updated.pdf";
        const string newTargetPdf = "target.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Locate the first LinkAnnotation in the document
                LinkAnnotation link = null;
                foreach (Page page in doc.Pages)
                {
                    foreach (Annotation annot in page.Annotations)
                    {
                        if (annot is LinkAnnotation la)
                        {
                            link = la;
                            break;
                        }
                    }
                    if (link != null) break;
                }

                if (link == null)
                {
                    Console.WriteLine("No link annotation found in the document.");
                }
                else
                {
                    // Create a GoToRemoteAction that points to a different PDF file (target.pdf)
                    // The constructor takes the file path and the page number in the remote PDF.
                    GoToRemoteAction remoteAction = new GoToRemoteAction(newTargetPdf, 1);

                    // Assign the new action to the link annotation
                    link.Action = remoteAction;
                }

                // Save the modified PDF (default PDF format)
                doc.Save(outputPath);
            }

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
