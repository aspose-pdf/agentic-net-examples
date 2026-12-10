// Add Image to PDF Footnote
//
// Loads a PDF, locates the first footnote using TextFragmentAbsorber, inserts an image into the
// footnote's Paragraphs collection, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string imageFile = "image.jpg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(imageFile))
        {
            Console.Error.WriteLine($"Image file not found: {imageFile}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Use TextFragmentAbsorber to locate a fragment that has a footnote (Note)
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            doc.Pages.Accept(absorber);

            Note footnote = null;
            foreach (TextFragment fragment in absorber.TextFragments)
            {
                if (fragment.FootNote != null)
                {
                    footnote = fragment.FootNote;
                    break;
                }
            }

            if (footnote == null)
            {
                Console.WriteLine("No footnote found in the document.");
            }
            else
            {
                // Create an Image object (Aspose.Pdf.Image) and set its stream
                Aspose.Pdf.Image img = new Aspose.Pdf.Image();
                using (FileStream imgStream = File.OpenRead(imageFile))
                {
                    img.ImageStream = imgStream;
                    // Add the image to the footnote's Paragraphs collection
                    footnote.Paragraphs.Add(img);
                }

                Console.WriteLine("Image added to footnote.");
            }

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPdf}'.");
    }
}
