// Add Background Image to PDF Page Using Stream
//
// Demonstrates creating a BackgroundArtifact, setting its BackgroundImage from a file stream,
// attaching it to the third page of a PDF, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string imagePath = "background.png";

        if (!File.Exists(inputPdf) || !File.Exists(imagePath))
        {
            Console.Error.WriteLine("Input PDF or background image not found.");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdf))
        {
            // Verify that the document has at least three pages (1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The PDF has fewer than three pages.");
                return;
            }

            // Open the image stream and create the background artifact
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                BackgroundArtifact bgArtifact = new BackgroundArtifact();
                // Assign the stream to the writable BackgroundImage property
                bgArtifact.BackgroundImage = imgStream;
                // Optionally set background color or other properties
                // bgArtifact.BackgroundColor = Color.LightGray;

                // Attach the artifact to page three
                Page pageThree = doc.Pages[3];
                pageThree.Artifacts.Add(bgArtifact);
                // imgStream will be closed automatically when exiting the using block
            }

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved with background on page 3: '{outputPdf}'.");
    }
}
