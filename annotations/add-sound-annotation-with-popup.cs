// Add Sound Annotation with Popup to PDF Page
//
// Demonstrates how to load a PDF, place a SoundAnnotation with a custom color, title, and linked
// PopupAnnotation on page 2, and save the modified document.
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
        const string soundPath = "sound.wav";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(soundPath))
        {
            Console.Error.WriteLine($"Sound file not found: {soundPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("Document has less than 2 pages.");
                return;
            }

            Page page = doc.Pages[2]; // 1‑based indexing

            // Define the rectangle for the sound annotation (llx, lly, urx, ury)
            Rectangle rect = new Rectangle(100, 500, 200, 600);

            // Create the sound annotation – constructor requires the sound file path
            SoundAnnotation soundAnno = new SoundAnnotation(page, rect, soundPath)
            {
                // Set a custom color (light blue)
                Color = Color.FromRgb(0.4f, 0.6f, 1.0f),
                // Optional icon – Speaker is the most common
                Icon = SoundIcon.Speaker,
                // Title shown in the popup (markup annotation property)
                Title = "Audio Note",
                // Text displayed in the popup when the annotation is opened
                Contents = "Click to play the attached sound."
            };

            // Create a popup annotation linked to the sound annotation
            Rectangle popupRect = new Rectangle(210, 500, 350, 600);
            PopupAnnotation popup = new PopupAnnotation(page, popupRect)
            {
                // The Title property does not exist on PopupAnnotation in this version – omit it
                Contents = "This is an audio annotation with a custom sound.",
                // Open = false keeps the popup closed until the user clicks the sound icon
                Open = false
            };

            // Associate the popup with the sound annotation
            soundAnno.Popup = popup;

            // Add annotations to the page (order does not matter)
            page.Annotations.Add(soundAnno);
            page.Annotations.Add(popup);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with sound annotation to '{outputPath}'.");
    }
}
