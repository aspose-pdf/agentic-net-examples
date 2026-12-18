// Add Different Background Images to PDF Pages
//
// Demonstrates how to assign a background image to individual PDF pages using BackgroundArtifact
// and image streams, then save the document.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths for input images and output PDF
        const string bgImagePath1 = "background1.jpg";
        const string bgImagePath2 = "background2.jpg";
        const string outputPdfPath = "result.pdf";

        // Verify image files exist
        if (!File.Exists(bgImagePath1) || !File.Exists(bgImagePath2))
        {
            Console.Error.WriteLine("One or more background images not found.");
            return;
        }

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // ---------- First page with first background ----------
            Page page1 = doc.Pages.Add();
            using (FileStream imgStream1 = File.OpenRead(bgImagePath1))
            {
                // BackgroundArtifact has a parameter‑less constructor. The image is supplied via the BackgroundImage property.
                BackgroundArtifact bgArtifact1 = new BackgroundArtifact();
                bgArtifact1.BackgroundImage = imgStream1; // stream is read when the document is saved
                page1.Artifacts.Add(bgArtifact1);
            }

            // ---------- Second page with second background ----------
            Page page2 = doc.Pages.Add();
            using (FileStream imgStream2 = File.OpenRead(bgImagePath2))
            {
                BackgroundArtifact bgArtifact2 = new BackgroundArtifact();
                bgArtifact2.BackgroundImage = imgStream2;
                page2.Artifacts.Add(bgArtifact2);
            }

            // Save the PDF to the specified path
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF created successfully at '{outputPdfPath}'.");
    }
}
