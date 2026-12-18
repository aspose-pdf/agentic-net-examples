// Replace Bookmark and Add Child Bookmark in PDF
//
// Demonstrates how to locate and remove an existing PDF bookmark, create a parent bookmark if
// needed, and add a new child bookmark with a page destination using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // needed for XYZExplicitDestination

class Program
{
    // Recursively search for an outline item and return it.
    static OutlineItemCollection FindOutlineItem(IEnumerable<OutlineItemCollection> collection, string title)
    {
        foreach (OutlineItemCollection item in collection)
        {
            if (item.Title == title)
                return item;

            // The item itself is enumerable – its children are iterated directly.
            OutlineItemCollection found = FindOutlineItem(item, title);
            if (found != null)
                return found;
        }
        return null;
    }

    static void Main()
    {
        const string inputPath = "sample.pdf";
        const string outputPath = "modify.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // 1. Remove the existing bookmark titled "Chapter One" if it exists.
            OutlineItemCollection chapterOne = FindOutlineItem(doc.Outlines, "Chapter One");
            if (chapterOne != null)
            {
                // "Chapter One" is assumed to be a top‑level outline; remove it from the root collection.
                doc.Outlines.Remove(chapterOne);
            }

            // 2. Locate (or create) the "Introduction" bookmark at the root level.
            OutlineItemCollection introduction = FindOutlineItem(doc.Outlines, "Introduction");
            if (introduction == null)
            {
                introduction = new OutlineItemCollection(doc.Outlines)
                {
                    Title = "Introduction"
                };
                doc.Outlines.Add(introduction);
            }

            // 3. Create the new child bookmark "New Section" pointing to page 4.
            // Use XYZExplicitDestination (implements IAppointment) as the Destination.
            OutlineItemCollection newSection = new OutlineItemCollection(doc.Outlines)
            {
                Title = "New Section",
                Destination = new XYZExplicitDestination(doc.Pages[4], 0, 0, 1.0)
            };

            // 4. Attach the new bookmark as a child of "Introduction".
            introduction.Add(newSection);

            // 5. Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
