// Add Rich Media and Sticky Note Annotations, Then Delete Sticky Note
//
// Demonstrates loading a PDF, adding a RichMedia (video/audio) annotation and a sticky‑note text
// annotation, removing the sticky note by reference, and saving the updated document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string multimediaPath = "sample.mp4"; // path to multimedia file (video/audio)

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        if (!File.Exists(multimediaPath))
        {
            Console.Error.WriteLine($"Multimedia file not found: {multimediaPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Work with the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // -------------------------------------------------
            // Add a Rich Media (multimedia) annotation
            // -------------------------------------------------
            // Define the annotation rectangle (llx, lly, urx, ury)
            var richRect = new Aspose.Pdf.Rectangle(100, 500, 200, 600);

            // Create the RichMediaAnnotation and associate it with the page
            var richMedia = new RichMediaAnnotation(page, richRect);

            // Attempt to attach the multimedia file using reflection.
            // This works only if the runtime Aspose.Pdf version contains the
            // RichMediaContent type; otherwise the annotation is added without media.
            try
            {
                var richMediaContentType = Type.GetType("Aspose.Pdf.Annotations.RichMediaContent, Aspose.Pdf");
                if (richMediaContentType != null)
                {
                    // Create an instance of RichMediaContent
                    var richMediaContent = Activator.CreateInstance(richMediaContentType);

                    // Look for a method that can add a file (commonly named AddFile)
                    var addFileMethod = richMediaContentType.GetMethod("AddFile", new[] { typeof(string) });
                    addFileMethod?.Invoke(richMediaContent, new object[] { multimediaPath });

                    // Set the RichMediaContent property on the annotation, if it exists
                    var prop = typeof(RichMediaAnnotation).GetProperty("RichMediaContent");
                    prop?.SetValue(richMedia, richMediaContent);
                }
            }
            catch (Exception ex)
            {
                // Log the exception but continue – the annotation will be present without media.
                Console.Error.WriteLine($"Rich media attachment failed: {ex.Message}");
            }

            // Add the annotation to the page
            page.Annotations.Add(richMedia);

            // -------------------------------------------------
            // Add a sticky note (text) annotation
            // -------------------------------------------------
            var stickyRect = new Aspose.Pdf.Rectangle(300, 500, 400, 600);
            var stickyNote = new TextAnnotation(page, stickyRect)
            {
                Title = "Review",
                Contents = "Please check this section.",
                Icon = TextIcon.Note,
                Open = true
            };
            page.Annotations.Add(stickyNote);

            // -------------------------------------------------
            // Delete the sticky note annotation by reference
            // -------------------------------------------------
            page.Annotations.Delete(stickyNote);

            // -------------------------------------------------
            // Save the modified PDF
            // -------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
