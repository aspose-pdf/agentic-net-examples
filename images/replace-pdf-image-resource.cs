// Replace PDF Image Resource by Index
//
// Loads a PDF, finds the first page with an image resource, replaces the image at one‑based index 1
// with a JPEG file, and saves the modified PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "source.pdf";
        const string replacementImage = "replacement0.jpg";
        const string outputPdf = "replaced0.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(replacementImage))
        {
            Console.Error.WriteLine($"Replacement image not found: {replacementImage}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdf))
        {
            bool imageReplaced = false;

            // Iterate through pages until we find a page that contains at least one image resource
            foreach (Page page in doc.Pages)
            {
                // XImageCollection uses one‑based indexing. Index 1 corresponds to the first image resource.
                if (page.Resources.Images.Count >= 1)
                {
                    // Replace the image at resource index 1 with the new JPEG file.
                    using (FileStream imgStream = File.OpenRead(replacementImage))
                    {
                        page.Resources.Images.Replace(1, imgStream);
                    }
                    imageReplaced = true;
                    break; // only replace the first matching image
                }
            }

            if (!imageReplaced)
            {
                Console.WriteLine("No image found at resource index 1 to replace.");
            }
            else
            {
                // Save the modified PDF
                doc.Save(outputPdf);
                Console.WriteLine($"Replaced PDF saved as '{outputPdf}'.");
            }
        }
    }
}
