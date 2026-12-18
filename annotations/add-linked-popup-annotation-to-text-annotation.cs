// Add Popup Annotation Linked to Text Annotation
//
// The example opens an existing PDF, creates a TextAnnotation on page two, adds a PopupAnnotation,
// links the popup to the text annotation, and saves the modified document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a second page.");
                return;
            }

            // Get page 2 (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[2];

            // Define the rectangle for the TextAnnotation (coordinates: llx, lly, urx, ury)
            Aspose.Pdf.Rectangle textRect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the TextAnnotation and set its properties
            TextAnnotation textAnno = new TextAnnotation(page, textRect)
            {
                Title    = "Note Title",
                Contents = "This is the linked text annotation.",
                Open     = true,
                Icon     = TextIcon.Comment
            };

            // Define the rectangle for the PopupAnnotation (where the popup will appear)
            Aspose.Pdf.Rectangle popupRect = new Aspose.Pdf.Rectangle(120, 560, 380, 720);

            // Create the PopupAnnotation
            PopupAnnotation popupAnno = new PopupAnnotation(page, popupRect);

            // Link the popup to the text annotation
            textAnno.Popup = popupAnno;          // establishes the parent/child relationship
            popupAnno.Parent = textAnno;         // optional, reinforces the link

            // Add both annotations to the page's annotation collection
            page.Annotations.Add(textAnno);
            page.Annotations.Add(popupAnno);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with linked annotations to '{outputPath}'.");
    }
}