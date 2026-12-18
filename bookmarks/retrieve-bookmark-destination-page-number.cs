// Retrieve Bookmark Destination Page Number and Save to Text File
//
// Loads a PDF, finds the page number that a specific bookmark points to, and writes that number to
// a text file while leaving the PDF unchanged.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string pdfPath = "sample.pdf";
        const string txtPath = "page.txt";
        const string bookmarkTitle = "Chapter One";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            int pageNumber = GetBookmarkPageNumber(doc, bookmarkTitle);
            if (pageNumber <= 0)
            {
                Console.Error.WriteLine($"Bookmark '{bookmarkTitle}' not found or does not point to a page.");
                return;
            }

            // Write the page number to a text file
            File.WriteAllText(txtPath, pageNumber.ToString());
        }

        Console.WriteLine($"Bookmark page number saved to '{txtPath}'.");
    }

    /// <summary>
    /// Searches the document outlines for a bookmark with the specified title and returns the
    /// destination page number (1‑based). Returns -1 if not found or if the destination cannot be resolved.
    /// </summary>
    private static int GetBookmarkPageNumber(Document doc, string title)
    {
        // The root collection is doc.Outlines (type OutlineCollection). Each entry is an OutlineItemCollection.
        foreach (OutlineItemCollection item in doc.Outlines)
        {
            if (string.Equals(item.Title, title, StringComparison.Ordinal))
            {
                // Try to resolve via Action (GoToAction) first.
                if (item.Action is GoToAction goAction && goAction.Destination != null)
                {
                    int? page = ExtractPageNumberFromDestination(goAction.Destination);
                    if (page.HasValue) return page.Value;
                }

                // Fallback: direct Destination on the outline item.
                if (item.Destination != null)
                {
                    int? page = ExtractPageNumberFromDestination(item.Destination);
                    if (page.HasValue) return page.Value;
                }

                // Destination exists but type is not one we handle.
                return -1;
            }
        }
        return -1; // not found
    }

    /// <summary>
    /// Attempts to extract a page number from a concrete explicit destination.
    /// Returns null if the destination type does not expose a page number.
    /// </summary>
    private static int? ExtractPageNumberFromDestination(IAppointment destination)
    {
        switch (destination)
        {
            case XYZExplicitDestination xyz:
                return xyz.PageNumber; // 1‑based
            case FitExplicitDestination fit:
                return fit.PageNumber;
            case FitHExplicitDestination fitH:
                return fitH.PageNumber;
            case FitVExplicitDestination fitV:
                return fitV.PageNumber;
            case FitRExplicitDestination fitR:
                return fitR.PageNumber;
            case NamedDestination named:
                // Named destinations may reference a page; attempt to resolve via the document.
                // Aspose.Pdf does not expose a direct page number, so we return null.
                return null;
            default:
                return null;
        }
    }
}
