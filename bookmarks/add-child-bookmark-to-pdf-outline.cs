// Add Subsection Header to a Tagged PDF
//
// Loads a PDF, verifies it is tagged, finds the "Chapter Three" header, creates a new subsection
// header "Section 3.1" and appends it as a child, then saves the modified document.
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
        const string inputPath = "sample.pdf";
        const string outputPath = "chapter3_child.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify that the document is tagged (IsTagged does not exist in the API)
            if (doc.TaggedContent == null)
            {
                Console.Error.WriteLine("The PDF is not a tagged document.");
                return;
            }

            ITaggedContent tagged = doc.TaggedContent;

            // Locate the header element whose text is "Chapter Three"
            HeaderElement chapterThree = null;
            var allHeaders = tagged.RootElement.FindElements<HeaderElement>(true);
            foreach (var hdr in allHeaders)
            {
                if (!string.IsNullOrEmpty(hdr.ActualText) &&
                    hdr.ActualText.Trim().Equals("Chapter Three", StringComparison.OrdinalIgnoreCase))
                {
                    chapterThree = hdr;
                    break;
                }
            }

            if (chapterThree == null)
            {
                Console.Error.WriteLine("Header \"Chapter Three\" not found.");
                return;
            }

            // Create a new subsection header "Section 3.1"
            HeaderElement section = tagged.CreateHeaderElement(2); // level 2 = subsection
            section.SetText("Section 3.1");
            // The HeaderElement does not expose an Open property; the element will be added as a child.

            // Append the new section under the "Chapter Three" header
            chapterThree.AppendChild(section);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
    }
}
