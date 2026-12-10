// Add and Reposition Image Stamp on PDF Page
//
// Shows how to load a PDF, add an image stamp to a specific page, assign an identifier to the
// stamp, and then move the stamp to a new location using Aspose.Pdf.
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
        const string inputPdf   = "input.pdf";   // source PDF
        const string outputPdf  = "output.pdf";  // result PDF
        const string stampImage = "stamp.png";   // image used as stamp
        const string stampId    = "stamp1";      // identifier for the stamp

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        // -------------------------------------------------
        // 1. Load the PDF and add an image stamp to page 5
        // -------------------------------------------------
        Document doc = new Document(inputPdf);

        const float stampWidth  = 100f; // adjust as needed
        const float stampHeight = 100f;

        // Create the ImageStamp (core API). ImageStamp does NOT expose a Name property.
        ImageStamp imgStamp = new ImageStamp(stampImage)
        {
            Width   = stampWidth,
            Height  = stampHeight,
            XIndent = 0,               // initial position (bottom‑left corner)
            YIndent = 0
        };

        // Add the stamp to page 5 (pages are 1‑based)
        Page targetPage = doc.Pages[5];
        targetPage.AddStamp(imgStamp);

        // The AddStamp call creates a StampAnnotation internally.  We retrieve that
        // annotation and assign our identifier so we can locate it later.
        if (targetPage.Annotations.Count > 0)
        {
            StampAnnotation createdStamp = (StampAnnotation)targetPage.Annotations[targetPage.Annotations.Count - 1];
            createdStamp.Name = stampId; // set identifier
        }

        // -------------------------------------------------
        // 2. Re‑position the stamp using its identifier
        // -------------------------------------------------
        // Locate the stamp by its Name and move it to (200,200).
        foreach (Annotation annot in targetPage.Annotations)
        {
            if (annot is StampAnnotation stampAnnot && stampAnnot.Name == stampId)
            {
                float newX = 200f;
                float newY = 200f;
                // Use Aspose.Pdf.Rectangle (PDF‑coordinate rectangle) – fully qualified to avoid ambiguity.
                stampAnnot.Rect = new Aspose.Pdf.Rectangle(newX, newY, newX + stampWidth, newY + stampHeight);
                break; // stamp found and moved – exit loop
            }
        }

        // Save the final PDF with the stamp in its new location
        doc.Save(outputPdf);
    }
}
