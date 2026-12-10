// Add Hierarchical Table of Contents to PDF
//
// Demonstrates how to create a multi‑level outline (TOC) in a PDF using Aspose.Pdf by adding
// Chapter and sub‑section headings with destinations and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_with_toc.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Root outline collection
            OutlineCollection root = doc.Outlines;

            // Level‑1 heading – Chapter 1
            OutlineItemCollection chapter1 = new OutlineItemCollection(root)
            {
                Title = "Chapter 1: Introduction",
                Open = true
            };
            root.Add(chapter1);

            // Level‑2 heading – child of Chapter 1
            OutlineItemCollection overview = new OutlineItemCollection(root)
            {
                Title = "1.1 Overview",
                Open = false
            };
            chapter1.Add(overview);

            // Another Level‑1 heading – Chapter 2
            OutlineItemCollection chapter2 = new OutlineItemCollection(root)
            {
                Title = "Chapter 2: Details",
                Open = true
            };
            root.Add(chapter2);

            // Set destinations – jump to the first page (adjust as needed)
            Page firstPage = doc.Pages[1];
            chapter1.Destination = new XYZExplicitDestination(firstPage.Number, 0, 0, 1);
            overview.Destination = new XYZExplicitDestination(firstPage.Number, 0, 0, 1);
            chapter2.Destination = new XYZExplicitDestination(firstPage.Number, 0, 0, 1);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with hierarchical TOC saved to '{outputPath}'.");
    }
}
