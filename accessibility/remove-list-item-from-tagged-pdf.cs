// Remove List Item from Tagged PDF Structure
//
// Demonstrates loading a PDF, navigating its logical structure to locate a list element, removing a
// list item (LI) using the Remove method, and saving the modified document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document actually contains a structure tree
            if (doc.TaggedContent == null)
            {
                Console.WriteLine("Document is not tagged; nothing to modify.");
                doc.Save(outputPath);
                return;
            }

            // Access the tagged content interface
            ITaggedContent tagged = doc.TaggedContent;

            // Root element of the logical structure (no cast needed)
            var root = tagged.RootElement;

            // Find any ListElement in the structure tree (recursive search)
            var listElements = root.FindElements<ListElement>(true);
            if (listElements.Count == 0)
            {
                Console.WriteLine("No list elements found in the document.");
                doc.Save(outputPath);
                return;
            }

            // Use the first list found
            ListElement list = listElements[0];

            // Ensure the list has at least one child (ListLIElement)
            if (list.ChildElements.Count == 0)
            {
                Console.WriteLine("The list has no items to remove.");
                doc.Save(outputPath);
                return;
            }

            // Retrieve the first child element
            Element firstChild = list.ChildElements[0];

            // Confirm it is a ListLIElement (list item) before removal
            if (firstChild is ListLIElement listItem)
            {
                // Remove the list item from its parent list. Either remove by index or call Remove() on the element.
                listItem.Remove();
                Console.WriteLine("Removed a list item from the list.");
            }
            else
            {
                Console.WriteLine("First child is not a ListLIElement; no removal performed.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
