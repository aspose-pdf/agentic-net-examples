// Add Sound Annotation to PDF Page 2
//
// The example loads an existing PDF, creates a SoundAnnotation with a title and popup rectangle on
// page 2, and saves the modified document.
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
        const string soundFile = "background.wav"; // optional: path to the sound file

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a page 2.");
                return;
            }

            // Page 2 where the annotation will be placed
            Page page = doc.Pages[2];

            // Define the popup rectangle (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
            // Fully qualify Rectangle to avoid ambiguity with System.Drawing
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Determine the sound file to embed (empty string if the file does not exist)
            string soundPath = File.Exists(soundFile) ? soundFile : string.Empty;

            // Create the SoundAnnotation. The constructor requires the sound file path.
            // If the path is empty the annotation will be created without an embedded sound.
            SoundAnnotation soundAnno = new SoundAnnotation(page, rect, soundPath)
            {
                // "Title" is not a property of SoundAnnotation; use Contents to store a label.
                Contents = "Background Music",
                // Optional: choose an icon that will appear on the page.
                Icon = SoundIcon.Speaker
            };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(soundAnno);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with SoundAnnotation to '{outputPath}'.");
    }
}
