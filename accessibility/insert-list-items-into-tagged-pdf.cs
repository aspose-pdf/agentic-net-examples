// Add List Structure to a Tagged PDF
//
// Demonstrates loading a PDF, enabling auto‑tagging, creating a list element with list items,
// inserting the items using InsertChild, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Text; // for Color if needed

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
            // Access the tagged content interface
            ITaggedContent tagged = doc.TaggedContent;

            // Enable auto‑tagging – the document will be tagged on Save if it is not already tagged
            AutoTaggingSettings.Default.EnableAutoTagging = true;

            // Root element of the structure tree
            StructureElement root = tagged.RootElement;

            // Create a List element and attach it to the root
            ListElement list = tagged.CreateListElement();
            list.AlternativeText = "Sample list";
            root.AppendChild(list); // AppendChild with one argument is the preferred form

            // Insert three ListItem (ListLI) children under the List using InsertChild
            for (int i = 1; i <= 3; i++)
            {
                // Create the list item container
                ListLIElement li = tagged.CreateListLIElement();

                // Create the label part (e.g., "1.")
                ListLblElement lbl = tagged.CreateListLblElement();
                SpanElement lblSpan = tagged.CreateSpanElement();
                lblSpan.SetText($"{i}.");
                lbl.AppendChild(lblSpan);

                // Create the body part (the actual item text)
                ListLBodyElement body = tagged.CreateListLBodyElement();
                ParagraphElement bodyPara = tagged.CreateParagraphElement();
                bodyPara.SetText($"Item {i}");
                body.AppendChild(bodyPara);

                // Assemble the list item
                li.AppendChild(lbl);
                li.AppendChild(body);

                // Insert the list item at the end of the current children collection
                int insertIndex = list.ChildElements.Count;
                list.InsertChild(li, insertIndex);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with list items saved to '{outputPath}'.");
    }
}
