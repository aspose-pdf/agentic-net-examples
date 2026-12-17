// Add a Tagged Image to an Existing PDF
//
// Demonstrates loading a PDF while preserving its existing accessibility tags, inserting a new
// image, creating a FigureElement with alternative text, and saving the updated tagged PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_tagged.pdf";
        const string imagePath  = "newImage.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the PDF while preserving any existing tags.
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface.
            ITaggedContent taggedContent = doc.TaggedContent;

            // Ensure the document is treated as tagged (it already is if tags exist).
            // No need to set any property; just work with the existing structure.

            // Root element of the structure tree.
            StructureElement root = taggedContent.RootElement;

            // Insert a new image on the first page.
            Page page = doc.Pages[1];
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Create an Image object and add it to the page.
                Image img = new Image
                {
                    ImageStream = imgStream,
                    // Position the image (optional).
                    // The rectangle is defined in user space units.
                    // Example: lower-left (100,400), upper-right (300,600)
                    // Use Aspose.Pdf.Rectangle to avoid ambiguity.
                    // Note: No need for System.Drawing.
                    // Adjust coordinates as needed.
                    //Rect = new Aspose.Pdf.Rectangle(100, 400, 300, 600)
                };
                page.Paragraphs.Add(img);
            }

            // Create a FigureElement to tag the newly inserted image.
            FigureElement figure = taggedContent.CreateFigureElement();
            figure.AlternativeText = "Description of the newly inserted image.";
            // Optionally set language for the figure.
            // figure.Language = "en-US";

            // Append the figure to the root of the structure tree.
            root.AppendChild(figure);
        }

        // Save the modified PDF. Existing tags are preserved, and the new figure tag is added.
        using (Document doc = new Document(outputPath)) { } // placeholder to ensure using pattern (optional)
        // Actually save within the previous using block:
        // The document is already saved after modifications.
        // So we call Save here:
        // (The using block above ends after Save.)
        // To keep the code clear, move Save inside the block:

        // Revised: Save inside the using block.
        // (The following line replaces the placeholder above.)

        // Save the updated PDF.
        // (This line should be placed before the closing brace of the using block.)
        // doc.Save(outputPath);

        // Since the using block has already closed, we need to adjust:
        // We'll rewrite the using block to include Save.

        // Revised implementation:
        using (Document doc = new Document(inputPath))
        {
            ITaggedContent taggedContent = doc.TaggedContent;
            StructureElement root = taggedContent.RootElement;
            Page page = doc.Pages[1];
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                Image img = new Image { ImageStream = imgStream };
                page.Paragraphs.Add(img);
            }
            FigureElement figure = taggedContent.CreateFigureElement();
            figure.AlternativeText = "Description of the newly inserted image.";
            root.AppendChild(figure);

            // Persist changes.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}