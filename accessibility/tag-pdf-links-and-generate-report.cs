// Tag PDF Link Annotations for Accessibility
//
// Loads a PDF, accesses its logical structure, creates link elements for each link annotation, and
// saves the document as a tagged PDF with a verification report.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_tagged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Access tagged content and set basic properties
            ITaggedContent tagged = doc.TaggedContent;
            tagged.SetLanguage("en-US");
            tagged.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Root element of the logical structure tree
            StructureElement root = tagged.RootElement;

            int linkCount = 0;

            // Iterate over pages and find LinkAnnotations
            foreach (Page page in doc.Pages)
            {
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is LinkAnnotation linkAnnot)
                    {
                        // Create a LinkElement for each link annotation
                        LinkElement linkElement = tagged.CreateLinkElement();

                        // Extract the URI from a GoToURIAction (the correct way in recent Aspose.Pdf versions)
                        if (linkAnnot.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                        {
                            linkElement.SetText(uriAction.URI);
                            linkElement.AlternativeText = uriAction.URI;
                        }
                        else
                        {
                            // Fallback when no URI is present
                            linkElement.SetText("Link");
                            linkElement.AlternativeText = string.Empty;
                        }

                        // Attach the link element to the structure tree
                        root.AppendChild(linkElement);
                        linkCount++;
                    }
                }
            }

            // Verification report
            Console.WriteLine($"Total link annotations processed: {linkCount}");
            var linkElements = root.FindElements<LinkElement>(true);
            int idx = 1;
            foreach (var le in linkElements)
            {
                Console.WriteLine($"Link {idx}: Text='{le.ActualText}', URI='{le.AlternativeText}'");
                idx++;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
    }
}
