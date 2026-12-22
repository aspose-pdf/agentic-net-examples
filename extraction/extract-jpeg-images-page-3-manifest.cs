// Extract Images from PDF Page 3 and Generate Manifest
//
// Loads a PDF, extracts all images from the third page, saves them as JPEG files, and writes a
// manifest text file listing the generated filenames.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string imagesFolder = "ExtractedImages";
        const string manifestPath = "manifest.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(imagesFolder);

        // List to hold generated JPEG filenames
        var jpegFiles = new List<string>();

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            Page pageThree = doc.Pages[3];

            // Iterate over all images on page three
            foreach (XImage img in pageThree.Resources.Images)
            {
                // Generate a unique JPEG filename
                string fileName = $"image_{Guid.NewGuid():N}.jpg";
                string filePath = Path.Combine(imagesFolder, fileName);

                // Save the image as JPEG (Aspose.Pdf will convert if needed)
                using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    img.Save(fs);
                }

                // Record the filename for the manifest
                jpegFiles.Add(fileName);
            }
        }

        // Write the manifest file (one JPEG filename per line)
        using (StreamWriter writer = new StreamWriter(manifestPath, false))
        {
            foreach (string name in jpegFiles)
            {
                writer.WriteLine(name);
            }
        }

        Console.WriteLine($"Extracted {jpegFiles.Count} JPEG image(s) to '{imagesFolder}'.");
        Console.WriteLine($"Manifest written to '{manifestPath}'.");
    }
}
