// Create FreeText Annotation Listing MIME Types of File Attachments
//
// The example opens a PDF, extracts MIME types from all FileAttachmentAnnotations, and adds a
// FreeTextAnnotation on the first page that lists those MIME types.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.Drawing; // for System.Drawing.Color used in DefaultAppearance
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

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

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Collect MIME types from all FileAttachmentAnnotations in the document
            List<string> mimeTypes = new List<string>();
            foreach (Page page in doc.Pages)
            {
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is FileAttachmentAnnotation fileAnnot)
                    {
                        // The MIME type is stored in the File property of the annotation
                        string mime = fileAnnot.File?.MIMEType ?? "unknown"; // Fixed property name
                        mimeTypes.Add(mime);
                    }
                }
            }

            // Prepare the text that will be shown in the FreeTextAnnotation
            string annotationText;
            if (mimeTypes.Count == 0)
            {
                annotationText = "No file attachment annotations found.";
            }
            else
            {
                // Use distinct values to avoid repetition
                annotationText = "MIME Types:\n" + string.Join("\n", new HashSet<string>(mimeTypes));
            }

            // Create a FreeTextAnnotation on the first page
            Page targetPage = doc.Pages[1]; // 1‑based indexing
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 400, 600);

            // FreeTextAnnotation requires a DefaultAppearance (font, size, color)
            DefaultAppearance appearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);
            FreeTextAnnotation freeText = new FreeTextAnnotation(targetPage, rect, appearance)
            {
                Contents = annotationText,
                // Background colour of the annotation
                Color = Aspose.Pdf.Color.LightGray,
                // Optional justification (centered, left, right)
                Justification = Justification.Left
            };

            // Define a simple border for the annotation (border colour is the annotation's Color property)
            freeText.Border = new Border(freeText) { Width = 1 };

            // Add the annotation to the page
            targetPage.Annotations.Add(freeText);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with FreeTextAnnotation to '{outputPath}'.");
    }
}
