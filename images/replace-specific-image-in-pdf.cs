// Replace Specific Image in PDF by Index
//
// Shows how to load a PDF, locate an image using its global 1‑based index, replace it with another
// image file, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "replaced4.pdf";
        const string replacementPath = "replacement4.gif";
        const int targetImageIndex = 4; // 1‑based index across the whole document

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(replacementPath))
        {
            Console.Error.WriteLine($"Replacement image not found: {replacementPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            int currentIndex = 0;
            bool replaced = false;

            foreach (Page page in doc.Pages)
            {
                // XImageCollection uses 1‑based indexing
                for (int i = 1; i <= page.Resources.Images.Count; i++)
                {
                    currentIndex++;
                    if (currentIndex == targetImageIndex)
                    {
                        // Replace the image at the found slot using the collection's Replace method
                        using (FileStream imgStream = File.OpenRead(replacementPath))
                        {
                            page.Resources.Images.Replace(i, imgStream);
                        }
                        replaced = true;
                        break;
                    }
                }
                if (replaced) break;
            }

            if (!replaced)
            {
                Console.Error.WriteLine($"Image index {targetImageIndex} not found in the document.");
            }

            doc.Save(outputPath);
        }

        Console.WriteLine($"Image replaced and saved to '{outputPath}'.");
    }
}
