// Render PDF Page 28 to PNG with Impact Font Substitution
//
// The example loads a PDF, registers a global font substitution to replace missing fonts with
// Impact, and renders the 28th page to a PNG image at 300 DPI using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;               // FontRepository, SimpleFontSubstitution
using Aspose.Pdf.Devices;           // PngDevice, Resolution

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "page28.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Register a global substitution so that any missing font is replaced with Impact.
        // SimpleFontSubstitution maps a source font name to a target font.
        // Adding a few common source fonts covers most cases where the original font is unavailable.
        FontRepository.Substitutions.Clear();
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Arial", "Impact"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Times New Roman", "Impact"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Helvetica", "Impact"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Calibri", "Impact"));
        // If the exact missing font name is known, add a substitution for it as well.

        using (Document doc = new Document(inputPath))
        {
            // Verify that page 28 exists (pages are 1‑based, collection is 0‑based index)
            if (doc.Pages.Count < 28)
            {
                Console.Error.WriteLine("The document contains fewer than 28 pages.");
                return;
            }

            // Render page 28 (index 27) to PNG at 300 DPI using core Aspose.Pdf APIs
            var resolution = new Resolution(300);
            var pngDevice = new PngDevice(resolution);

            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                pngDevice.Process(doc.Pages[27], outStream);
            }
        }

        Console.WriteLine($"Page 28 rendered to PNG at '{outputPath}'.");
    }
}
