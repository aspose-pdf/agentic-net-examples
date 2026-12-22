// Redact Overlapping Rectangles on PDF Pages
//
// Shows how to load a PDF, add colored redaction annotations to pages 2 and 3, flatten them to
// apply the redactions, and save the resulting document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Facades;
// Alias the nested FlattenSettings class for clarity
using FlattenSettings = Aspose.Pdf.Forms.Form.FlattenSettings;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "redacted_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the PDF to the annotation editor (PdfAnnotationEditor is not IDisposable)
            var editor = new PdfAnnotationEditor();
            editor.BindPdf(inputPath);

            // Helper to add a redaction annotation with a fill color
            void AddRedaction(int pageNumber, Rectangle rect, Color fillColor)
            {
                // Pages collection is 1‑based
                Page page = editor.Document.Pages[pageNumber];
                var redaction = new RedactionAnnotation(page, rect)
                {
                    FillColor = fillColor,
                    // Optional: you can set OverlayText, BorderColor, etc.
                };
                page.Annotations.Add(redaction);
            }

            // Define overlapping rectangles for page 2
            Rectangle rect2a = new Rectangle(100, 500, 200, 600); // llx, lly, urx, ury
            Rectangle rect2b = new Rectangle(150, 550, 250, 650);
            AddRedaction(2, rect2a, Color.Yellow);
            AddRedaction(2, rect2b, Color.LightGray);

            // Define overlapping rectangles for page 3
            Rectangle rect3a = new Rectangle(120, 400, 220, 500);
            Rectangle rect3b = new Rectangle(170, 450, 270, 550);
            AddRedaction(3, rect3a, Color.Cyan);
            AddRedaction(3, rect3b, Color.Pink);

            // Prepare flatten settings – enable redaction application
            var settings = new FlattenSettings
            {
                ApplyRedactions = true,
                // The other flags can stay false (default) unless you need them
                CallEvents = false,
                HideButtons = false,
                UpdateAppearances = false
            };

            // Flatten annotations – this will apply the redactions and remove them from the page content
            editor.FlatteningAnnotations(settings);

            // Save the modified PDF
            editor.Save(outputPath);
            Console.WriteLine($"Redacted PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
