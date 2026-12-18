// Update Section Title Under Chapter One Bookmark
//
// Demonstrates loading a PDF, navigating its tagged structure to locate the "Chapter One" header,
// modifying the text of its first child element, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath  = "sample.pdf";
        const string outputPath = "childupdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            ITaggedContent taggedContent = doc.TaggedContent;
            StructureElement root = taggedContent.RootElement;

            // Find the header element with text "Chapter One"
            HeaderElement chapterOne = null;
            foreach (HeaderElement hdr in root.FindElements<HeaderElement>(true))
            {
                if (hdr.ActualText == "Chapter One")
                {
                    chapterOne = hdr;
                    break;
                }
            }

            if (chapterOne == null)
            {
                Console.Error.WriteLine("Chapter One not found.");
                return;
            }

            // Get the first child under the chapter header
            if (chapterOne.ChildElements.Count == 0)
            {
                Console.Error.WriteLine("Chapter One has no child elements.");
                return;
            }

            // The first child is expected to be a paragraph; set its text
            if (chapterOne.ChildElements[0] is ParagraphElement para)
            {
                para.SetText("Section 1.1 Revised");
            }
            else if (chapterOne.ChildElements[0] is StructureElement se && se is HeaderElement hdrChild)
            {
                hdrChild.SetText("Section 1.1 Revised");
            }
            else
            {
                Console.Error.WriteLine("First child is not a paragraph or header element.");
                return;
            }

            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}