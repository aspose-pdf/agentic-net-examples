// Add a Tagged Image to an Existing PDF
//
// Shows how to load a PDF while preserving its existing tags, insert an image using an ImageStamp,
// and create a Figure element to tag the new image for accessibility before saving the document.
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
        const string inputPdf  = "input.pdf";
        const string outputPdf = "output_tagged.pdf";
        const string imagePath = "newImage.jpg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Load the PDF while preserving any existing tags
            using (Document doc = new Document(inputPdf))
            {
                // Access the tagged content interface
                ITaggedContent taggedContent = doc.TaggedContent;

                // Optional: set language and title for the document
                taggedContent.SetLanguage("en-US");
                taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPdf));

                // Insert the image onto the first page using an ImageStamp
                Page page = doc.Pages[1];
                ImageStamp imgStamp = new ImageStamp(imagePath)
                {
                    // Position the image (example values)
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Center,
                    // Ensure the image is placed on top of existing content
                    Background = false
                };
                page.AddStamp(imgStamp);

                // Create a new Figure element to tag the inserted image
                StructureElement root = taggedContent.RootElement; // no cast needed
                FigureElement figure = taggedContent.CreateFigureElement();
                figure.AlternativeText = "Description of the newly inserted image.";
                root.AppendChild(figure); // attach the figure to the structure tree

                // Save the modified PDF (tags are preserved automatically)
                doc.Save(outputPdf);
            }

            Console.WriteLine($"Tagged PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}