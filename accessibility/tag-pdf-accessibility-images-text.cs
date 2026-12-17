// Automatically Tag PDF Content and Add Alt Text to Images
//
// Demonstrates loading a PDF, enabling automatic tagging, setting language and title metadata,
// adding alternative text to each image, and saving the tagged PDF for accessibility.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "tagged_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Enable automatic tagging of all content (text, images, tables, etc.)
            AutoTaggingSettings.Default.EnableAutoTagging = true;

            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Set language and title for the tagged PDF
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // OPTIONAL: provide explicit alternative text for each image resource
            foreach (Page page in doc.Pages)
            {
                foreach (XImage img in page.Resources.Images)
                {
                    // The alt text can be generic or derived from context; here we use a placeholder
                    img.TrySetAlternativeText("Image description", page);
                }
            }

            // No need to call PreSave(); simply save the document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}