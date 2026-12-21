// Update TextFragment in PDF from XML Template
//
// Loads an XML template as a PDF document, locates a TextFragment by its identifier, replaces its
// text, and saves the modified document as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string xmlTemplatePath = "template.xml";
        const string outputPdfPath   = "output.pdf";
        const string targetText      = "myTextId";          // Text of the fragment to modify
        const string newText         = "Updated text content";

        if (!File.Exists(xmlTemplatePath))
        {
            Console.Error.WriteLine($"Template not found: {xmlTemplatePath}");
            return;
        }

        try
        {
            // Load the XML template as a PDF document
            using (Document doc = new Document(xmlTemplatePath, new XmlLoadOptions()))
            {
                TextFragment targetFragment = null;

                // Search all pages for a TextFragment whose Text matches the target identifier
                foreach (Page page in doc.Pages)
                {
                    targetFragment = page.Paragraphs
                                         .OfType<TextFragment>()
                                         .FirstOrDefault(tf => tf.Text != null &&
                                                               tf.Text.Equals(targetText, StringComparison.Ordinal));
                    if (targetFragment != null)
                        break;
                }

                if (targetFragment == null)
                {
                    Console.Error.WriteLine($"TextFragment with text '{targetText}' not found.");
                }
                else
                {
                    // Replace the fragment's content with the new text
                    targetFragment.Text = newText;
                }

                // Save the modified document as PDF
                doc.Save(outputPdfPath);
                Console.WriteLine($"PDF saved to '{outputPdfPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
