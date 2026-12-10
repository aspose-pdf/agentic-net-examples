// Add and Move a Page Stamp in a PDF
//
// Demonstrates how to load a PDF, add a StampAnnotation to page 8, save the document, then reload
// it, locate the stamp by its name, move it by adjusting its rectangle, and save the updated PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string stampedPath = "stamped.pdf";
        const string movedStampPath = "stamped_moved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Load the PDF and add a page stamp to page 8
        // ------------------------------------------------------------
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 8 pages
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("Document does not contain page 8.");
                return;
            }

            // Define the stamp rectangle (lower‑left x/y, upper‑right x/y)
            Aspose.Pdf.Rectangle stampRect = new Aspose.Pdf.Rectangle(100, 500, 200, 600);

            // Create the stamp annotation
            StampAnnotation stamp = new StampAnnotation(doc.Pages[8], stampRect)
            {
                Opacity = 0.5,
                // Assign a name so we can locate the stamp later (no Id property in core API)
                Name = "MyPageStamp"
            };

            // Add the stamp to the page's annotation collection
            doc.Pages[8].Annotations.Add(stamp);

            // Save the document with the newly added stamp
            doc.Save(stampedPath);
        }

        // ------------------------------------------------------------
        // 2. Load the stamped PDF, locate the stamp by its Name, move it, and save again
        // ------------------------------------------------------------
        using (Document doc = new Document(stampedPath))
        {
            // Page 8 must still exist
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("Document does not contain page 8.");
                return;
            }

            // Find the stamp annotation we added earlier
            StampAnnotation stamp = null;
            foreach (Annotation annot in doc.Pages[8].Annotations)
            {
                if (annot is StampAnnotation s && s.Name == "MyPageStamp")
                {
                    stamp = s;
                    break;
                }
            }

            if (stamp == null)
            {
                Console.Error.WriteLine("Stamp not found on page 8.");
                return;
            }

            // Move the stamp by changing its rectangle (example: shift 50 units right/up)
            Aspose.Pdf.Rectangle oldRect = stamp.Rect;
            Aspose.Pdf.Rectangle newRect = new Aspose.Pdf.Rectangle(
                oldRect.LLX + 50, // new lower‑left X
                oldRect.LLY + 50, // new lower‑left Y
                oldRect.URX + 50, // new upper‑right X
                oldRect.URY + 50  // new upper‑right Y
            );
            stamp.Rect = newRect;

            // Save the document with the moved stamp
            doc.Save(movedStampPath);
        }

        Console.WriteLine($"Stamp added and saved to '{stampedPath}'.");
        Console.WriteLine($"Stamp moved and saved to '{movedStampPath}'.");
    }
}
